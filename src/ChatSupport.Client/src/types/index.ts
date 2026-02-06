export type SessionStatus = 'Queued' | 'Active' | 'Completed' | 'Inactive' | 'Refused';

export interface CreateSessionResponse {
  success: boolean;
  sessionId: string | null;
  message: string;
  queuePosition: number;
}

export interface PollResponse {
  sessionId: string;
  status: SessionStatus;
  assignedAgentId: string | null;
  queuePosition: number;
}

export interface ChatSession {
  id: string;
  createdAt: string;
  lastPollAt: string;
  status: SessionStatus;
  assignedAgentId: string | null;
  pollCount: number;
  missedPollCount: number;
  isFromOverflow: boolean;
}

export interface QueueStatusResponse {
  currentQueueLength: number;
  maxQueueLength: number;
  activeTeam: string;
  isOverflowActive: boolean;
  totalCapacity: number;
  usedCapacity: number;
  availableCapacity: number;
  overflowQueueLength: number;
  overflowMaxQueueLength: number;
}

export interface AgentStatusResponse {
  id: string;
  name: string;
  seniority: string;
  team: string;
  currentChatCount: number;
  maxConcurrentChats: number;
  isAvailable: boolean;
  isShiftEnding: boolean;
}

export interface AgentListResponse {
  agents: AgentStatusResponse[];
  currentShiftTeam: string;
  isOverflowActive: boolean;
}

export interface ShiftStatusResponse {
  currentTeam: string;
  shiftStart: string;
  shiftEnd: string;
  currentTime: string;
  nextTeam: string;
  timeUntilShiftChange: string;
  isSimulatedTime: boolean;
  simulationSpeedLabel: string;
  realTime: string;
}

export interface TimeSettingsResponse {
  isSimulatedMode: boolean;
  simulationSpeed: number;
  simulationSpeedLabel: string;
  currentTime: string;
  realTime: string;
}

export interface SetTimeSettingsRequest {
  isSimulatedMode: boolean;
  simulationSpeed: number;
}

export interface ActiveSession {
  id: string;
  status: SessionStatus;
  queuePosition: number;
  assignedAgentId: string | null;
  isPolling: boolean;
}
