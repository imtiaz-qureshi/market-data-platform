# Deployment Guide

## Overview

This guide covers deployment strategies for the Market Data Platform across different environments, from local development to enterprise production deployments.

## Prerequisites

### System Requirements

**Minimum**:
- CPU: 2 cores
- RAM: 4GB
- Storage: 10GB
- Network: 100 Mbps

**Recommended Production**:
- CPU: 8+ cores
- RAM: 16GB+
- Storage: 100GB+ SSD
- Network: 1 Gbps+

### Software Dependencies

- Docker 20.10+
- Docker Compose 2.0+
- .NET 9.0 SDK (for development)
- Node.js 18+ (for development)

## Environment Configurations

### Development Environment

**Purpose**: Local development and testing

```bash
# Clone repository
git clone <repository-url>
cd market-data-platform

# Backend development
cd backend
dotnet restore
dotnet run --project MarketData.Api

# Frontend development (separate terminal)
cd frontend/market-data-ui
npm install
npm run dev
```

**URLs**:
- Backend: `http://localhost:5001`
- Frontend: `http://localhost:5173`
- SignalR Hub: `ws://localhost:5001/marketHub`

### Staging Environment

**Purpose**: Pre-production testing and validation

```bash
# Build and deploy with Docker Compose
docker-compose -f docker-compose.staging.yml up -d

# Verify deployment
curl http://localhost:5001/health
curl http://localhost:3000/health
```

### Production Environment

**Purpose**: Live production system

## Docker Deployment

### Single Server Deployment

```bash
# Production deployment
docker-compose up -d

# Verify services
docker-compose ps
docker-compose logs -f

# Health checks
curl http://localhost:5001/health
curl http://localhost:3000/health
```

### Multi-Server Deployment

```yaml
# docker-compose.prod.yml
version: '3.8'

services:
  backend:
    image: marketdata/api:latest
    deploy:
      replicas: 3
      resources:
        limits:
          cpus: '2'
          memory: 2G
        reservations:
          cpus: '1'
          memory: 1G
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - ConnectionStrings__Redis=redis:6379
    networks:
      - backend-network

  frontend:
    image: marketdata/ui:latest
    deploy:
      replicas: 2
    networks:
      - frontend-network

  nginx:
    image: nginx:alpine
    ports:
      - "80:80"
      - "443:443"
    volumes:
      - ./nginx.prod.conf:/etc/nginx/nginx.conf
      - ./ssl:/etc/nginx/ssl
    networks:
      - frontend-network
      - backend-network

  redis:
    image: redis:alpine
    volumes:
      - redis-data:/data
    networks:
      - backend-network

networks:
  frontend-network:
  backend-network:

volumes:
  redis-data:
```

## Kubernetes Deployment

### Namespace Setup

```yaml
# namespace.yaml
apiVersion: v1
kind: Namespace
metadata:
  name: market-data
  labels:
    name: market-data
```

### ConfigMap

```yaml
# configmap.yaml
apiVersion: v1
kind: ConfigMap
metadata:
  name: market-data-config
  namespace: market-data
data:
  appsettings.json: |
    {
      "MarketData": {
        "SimulationSettings": {
          "TickIntervalMs": 100,
          "InitialPrice": 100.0,
          "MaxPriceChange": 0.5,
          "MaxVolume": 100
        }
      },
      "Serilog": {
        "MinimumLevel": {
          "Default": "Information"
        }
      }
    }
```

### Backend Deployment

```yaml
# backend-deployment.yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: market-data-api
  namespace: market-data
spec:
  replicas: 3
  selector:
    matchLabels:
      app: market-data-api
  template:
    metadata:
      labels:
        app: market-data-api
    spec:
      containers:
      - name: api
        image: marketdata/api:latest
        ports:
        - containerPort: 8080
        env:
        - name: ASPNETCORE_ENVIRONMENT
          value: "Production"
        - name: ASPNETCORE_URLS
          value: "http://+:8080"
        resources:
          requests:
            memory: "512Mi"
            cpu: "250m"
          limits:
            memory: "2Gi"
            cpu: "1000m"
        livenessProbe:
          httpGet:
            path: /health/live
            port: 8080
          initialDelaySeconds: 30
          periodSeconds: 10
        readinessProbe:
          httpGet:
            path: /health/ready
            port: 8080
          initialDelaySeconds: 5
          periodSeconds: 5
        volumeMounts:
        - name: config
          mountPath: /app/appsettings.json
          subPath: appsettings.json
      volumes:
      - name: config
        configMap:
          name: market-data-config
```

### Service Configuration

```yaml
# service.yaml
apiVersion: v1
kind: Service
metadata:
  name: market-data-api-service
  namespace: market-data
spec:
  selector:
    app: market-data-api
  ports:
  - protocol: TCP
    port: 80
    targetPort: 8080
  type: ClusterIP
---
apiVersion: v1
kind: Service
metadata:
  name: market-data-ui-service
  namespace: market-data
spec:
  selector:
    app: market-data-ui
  ports:
  - protocol: TCP
    port: 80
    targetPort: 8080
  type: ClusterIP
```

### Ingress Configuration

```yaml
# ingress.yaml
apiVersion: networking.k8s.io/v1
kind: Ingress
metadata:
  name: market-data-ingress
  namespace: market-data
  annotations:
    kubernetes.io/ingress.class: nginx
    cert-manager.io/cluster-issuer: letsencrypt-prod
    nginx.ingress.kubernetes.io/websocket-services: market-data-api-service
    nginx.ingress.kubernetes.io/proxy-read-timeout: "3600"
    nginx.ingress.kubernetes.io/proxy-send-timeout: "3600"
spec:
  tls:
  - hosts:
    - api.marketdata.company.com
    - app.marketdata.company.com
    secretName: market-data-tls
  rules:
  - host: api.marketdata.company.com
    http:
      paths:
      - path: /
        pathType: Prefix
        backend:
          service:
            name: market-data-api-service
            port:
              number: 80
  - host: app.marketdata.company.com
    http:
      paths:
      - path: /
        pathType: Prefix
        backend:
          service:
            name: market-data-ui-service
            port:
              number: 80
```

## Cloud Deployments

### AWS ECS

```json
{
  "family": "market-data-api",
  "networkMode": "awsvpc",
  "requiresCompatibilities": ["FARGATE"],
  "cpu": "1024",
  "memory": "2048",
  "executionRoleArn": "arn:aws:iam::account:role/ecsTaskExecutionRole",
  "taskRoleArn": "arn:aws:iam::account:role/ecsTaskRole",
  "containerDefinitions": [
    {
      "name": "market-data-api",
      "image": "marketdata/api:latest",
      "portMappings": [
        {
          "containerPort": 8080,
          "protocol": "tcp"
        }
      ],
      "environment": [
        {
          "name": "ASPNETCORE_ENVIRONMENT",
          "value": "Production"
        }
      ],
      "logConfiguration": {
        "logDriver": "awslogs",
        "options": {
          "awslogs-group": "/ecs/market-data-api",
          "awslogs-region": "us-east-1",
          "awslogs-stream-prefix": "ecs"
        }
      },
      "healthCheck": {
        "command": [
          "CMD-SHELL",
          "curl -f http://localhost:8080/health || exit 1"
        ],
        "interval": 30,
        "timeout": 5,
        "retries": 3,
        "startPeriod": 60
      }
    }
  ]
}
```

### Azure Container Instances

```yaml
# azure-container-group.yaml
apiVersion: 2019-12-01
location: eastus
name: market-data-platform
properties:
  containers:
  - name: market-data-api
    properties:
      image: marketdata/api:latest
      resources:
        requests:
          cpu: 1
          memoryInGb: 2
      ports:
      - port: 8080
        protocol: TCP
      environmentVariables:
      - name: ASPNETCORE_ENVIRONMENT
        value: Production
  - name: market-data-ui
    properties:
      image: marketdata/ui:latest
      resources:
        requests:
          cpu: 0.5
          memoryInGb: 1
      ports:
      - port: 80
        protocol: TCP
  osType: Linux
  ipAddress:
    type: Public
    ports:
    - protocol: TCP
      port: 8080
    - protocol: TCP
      port: 80
  restartPolicy: Always
type: Microsoft.ContainerInstance/containerGroups
```

## Environment Variables

### Backend Configuration

```bash
# Required
ASPNETCORE_ENVIRONMENT=Production
ASPNETCORE_URLS=http://+:8080

# Optional
SERILOG__MINIMUMLEVEL__DEFAULT=Information
MARKETDATA__SIMULATIONSETTINGS__TICKINTERVALMS=200
MARKETDATA__SIMULATIONSETTINGS__INITIALPRICE=100.0
```

### Frontend Configuration

```bash
# Build-time variables
VITE_API_BASE_URL=https://api.marketdata.company.com
VITE_SIGNALR_HUB_URL=wss://api.marketdata.company.com/marketHub
```

## SSL/TLS Configuration

### Development (Self-Signed)

```bash
# Generate development certificate
dotnet dev-certs https --trust
```

### Production (Let's Encrypt)

```nginx
server {
    listen 443 ssl http2;
    server_name api.marketdata.company.com;

    ssl_certificate /etc/letsencrypt/live/api.marketdata.company.com/fullchain.pem;
    ssl_certificate_key /etc/letsencrypt/live/api.marketdata.company.com/privkey.pem;
    
    ssl_protocols TLSv1.2 TLSv1.3;
    ssl_ciphers ECDHE-RSA-AES256-GCM-SHA512:DHE-RSA-AES256-GCM-SHA512;
    ssl_prefer_server_ciphers off;
    
    location / {
        proxy_pass http://backend:8080;
        proxy_http_version 1.1;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection "upgrade";
        proxy_set_header Host $host;
        proxy_cache_bypass $http_upgrade;
    }
}
```

## Monitoring Setup

### Prometheus Configuration

```yaml
# prometheus.yml
global:
  scrape_interval: 15s

scrape_configs:
  - job_name: 'market-data-api'
    static_configs:
      - targets: ['market-data-api:8080']
    metrics_path: /metrics
    scrape_interval: 5s
```

### Grafana Dashboard

```json
{
  "dashboard": {
    "title": "Market Data Platform",
    "panels": [
      {
        "title": "Ticks per Second",
        "type": "graph",
        "targets": [
          {
            "expr": "rate(market_data_ticks_total[1m])",
            "legendFormat": "{{symbol}}"
          }
        ]
      }
    ]
  }
}
```

## Backup and Recovery

### Data Backup

```bash
# Backup logs
docker run --rm -v market-data_logs:/data -v $(pwd):/backup alpine tar czf /backup/logs-$(date +%Y%m%d).tar.gz /data

# Backup configuration
kubectl get configmap market-data-config -o yaml > config-backup.yaml
```

### Disaster Recovery

```bash
# Restore from backup
docker-compose down
docker volume rm market-data_logs
docker volume create market-data_logs
docker run --rm -v market-data_logs:/data -v $(pwd):/backup alpine tar xzf /backup/logs-20241218.tar.gz -C /data --strip 1
docker-compose up -d
```

## Troubleshooting

### Common Issues

**SignalR Connection Failures**:
```bash
# Check WebSocket support
curl -i -N -H "Connection: Upgrade" -H "Upgrade: websocket" http://localhost:5001/marketHub
```

**High Memory Usage**:
```bash
# Monitor container resources
docker stats market-data-api
kubectl top pods -n market-data
```

**Performance Issues**:
```bash
# Check application logs
docker-compose logs -f backend
kubectl logs -f deployment/market-data-api -n market-data
```

### Health Check Verification

```bash
# Automated health check script
#!/bin/bash
set -e

echo "Checking backend health..."
curl -f http://localhost:5001/health || exit 1

echo "Checking frontend health..."
curl -f http://localhost:3000/health || exit 1

echo "Checking SignalR connectivity..."
# Add SignalR connection test

echo "All health checks passed!"
```

## Security Considerations

### Network Security
- Use HTTPS/WSS in production
- Configure firewall rules
- Implement rate limiting
- Use VPN for internal access

### Container Security
- Run as non-root user
- Use minimal base images
- Scan images for vulnerabilities
- Keep dependencies updated

### Access Control
- Implement authentication
- Use RBAC in Kubernetes
- Audit access logs
- Rotate secrets regularly