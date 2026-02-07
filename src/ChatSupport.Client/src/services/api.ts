import axios from 'axios';
import type {
  CreateSessionResponse,
  PollResponse,
  QueueStatusResponse,
  AgentListResponse,
  ShiftStatusResponse,
  ChatSession,
  TimeSettingsResponse,
  SetTimeSettingsRequest
} from '../types';

// Use environment variable or fallback to default
const API_BASE_URL = import.meta.env.VITE_API_URL || 'https://localhost:7001/api';

const api = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
});

export const chatApi = {
  createSession: async (): Promise<CreateSessionResponse> => {
    const response = await api.post<CreateSessionResponse>('/chat/session');
    return response.data;
  },

  pollSession: async (sessionId: string): Promise<PollResponse> => {
    const response = await api.get<PollResponse>(`/chat/session/${sessionId}/poll`);
    return response.data;
  },

  endSession: async (sessionId: string): Promise<void> => {
    await api.delete(`/chat/session/${sessionId}`);
  },

  getSession: async (sessionId: string): Promise<ChatSession> => {
    const response = await api.get<ChatSession>(`/chat/session/${sessionId}`);
    return response.data;
  },
};

export const statusApi = {
  getQueueStatus: async (): Promise<QueueStatusResponse> => {
    const response = await api.get<QueueStatusResponse>('/status/queue');
    return response.data;
  },

  getAgentStatus: async (): Promise<AgentListResponse> => {
    const response = await api.get<AgentListResponse>('/status/agents');
    return response.data;
  },

  getShiftStatus: async (): Promise<ShiftStatusResponse> => {
    const response = await api.get<ShiftStatusResponse>('/status/shift');
    return response.data;
  },

  activateOverflow: async (): Promise<{ success: boolean; message: string }> => {
    const response = await api.post<{ success: boolean; message: string }>('/status/overflow/activate');
    return response.data;
  },

  deactivateOverflow: async (): Promise<{ success: boolean; message: string }> => {
    const response = await api.post<{ success: boolean; message: string }>('/status/overflow/deactivate');
    return response.data;
  },

  getTimeSettings: async (): Promise<TimeSettingsResponse> => {
    const response = await api.get<TimeSettingsResponse>('/status/time');
    return response.data;
  },

  setTimeSettings: async (settings: SetTimeSettingsRequest): Promise<TimeSettingsResponse> => {
    const response = await api.post<TimeSettingsResponse>('/status/time', settings);
    return response.data;
  },

  resetTimeSimulation: async (): Promise<void> => {
    await api.post('/status/time/reset');
  },
};

export const setApiBaseUrl = (url: string) => {
  api.defaults.baseURL = url;
};
