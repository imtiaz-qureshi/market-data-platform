import * as signalR from "@microsoft/signalr";

// Get backend URL from global config or environment variable
const getBackendUrl = (): string => {
  // In production (Docker), use the global config set by the entrypoint script
  if (typeof window !== 'undefined' && (window as any).APP_CONFIG?.BACKEND_URL) {
    const url = (window as any).APP_CONFIG.BACKEND_URL;
    if (url !== 'VITE_BACKEND_URL_PLACEHOLDER') {
      return url;
    }
  }
  
  // In development, use Vite environment variable
  return import.meta.env.VITE_BACKEND_URL || "http://127.0.0.1:5044";
};

const backendUrl = getBackendUrl();

export const connection = new signalR.HubConnectionBuilder()
  .withUrl(`${backendUrl}/marketHub`)
  .withAutomaticReconnect()
  .build();

export interface Tick {
  symbol: string;
  price: number;
  volume: number;
  timestamp: string;
  vwap: number;
}
