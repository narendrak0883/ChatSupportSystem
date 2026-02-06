import { useState, useEffect, useRef, useCallback } from 'react';
import { chatApi } from '../services/api';
import type { ActiveSession, SessionStatus } from '../types';

interface ChatSimulatorProps {
  onSessionChange: () => void;
}

export const ChatSimulator = ({ onSessionChange }: ChatSimulatorProps) => {
  const [sessions, setSessions] = useState<ActiveSession[]>([]);
  const [isCreating, setIsCreating] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const pollingIntervals = useRef<Map<string, ReturnType<typeof setInterval>>>(new Map());

  const stopPolling = useCallback((sessionId: string) => {
    const interval = pollingIntervals.current.get(sessionId);
    if (interval) {
      clearInterval(interval);
      pollingIntervals.current.delete(sessionId);
    }
  }, []);

  const startPolling = useCallback((sessionId: string) => {
    if (pollingIntervals.current.has(sessionId)) {
      return;
    }

    const interval = setInterval(async () => {
      try {
        const response = await chatApi.pollSession(sessionId);
        setSessions(prev => prev.map(s => {
          if (s.id === sessionId) {
            return {
              ...s,
              status: response.status as SessionStatus,
              queuePosition: response.queuePosition,
              assignedAgentId: response.assignedAgentId,
            };
          }
          return s;
        }));
        onSessionChange();

        if (response.status === 'Completed' || response.status === 'Inactive') {
          stopPolling(sessionId);
          setSessions(prev => prev.map(s =>
            s.id === sessionId ? { ...s, isPolling: false } : s
          ));
        }
      } catch {
        stopPolling(sessionId);
        setSessions(prev => prev.map(s =>
          s.id === sessionId ? { ...s, isPolling: false, status: 'Inactive' } : s
        ));
      }
    }, 1000);

    pollingIntervals.current.set(sessionId, interval);
  }, [onSessionChange, stopPolling]);

  useEffect(() => {
    return () => {
      pollingIntervals.current.forEach((interval) => clearInterval(interval));
    };
  }, []);

  const createSession = async () => {
    setIsCreating(true);
    setError(null);
    try {
      const response = await chatApi.createSession();
      if (response.success && response.sessionId) {
        const newSession: ActiveSession = {
          id: response.sessionId,
          status: 'Queued',
          queuePosition: response.queuePosition,
          assignedAgentId: null,
          isPolling: true,
        };
        setSessions(prev => [...prev, newSession]);
        startPolling(response.sessionId);
        onSessionChange();
      } else {
        setError(response.message);
      }
    } catch (err) {
      setError('Failed to create session. Is the server running?');
    } finally {
      setIsCreating(false);
    }
  };

  const endSession = async (sessionId: string) => {
    try {
      stopPolling(sessionId);
      await chatApi.endSession(sessionId);
      setSessions(prev => prev.filter(s => s.id !== sessionId));
      onSessionChange();
    } catch {
      setError('Failed to end session');
    }
  };

  const togglePolling = (sessionId: string, currentlyPolling: boolean) => {
    if (currentlyPolling) {
      stopPolling(sessionId);
      setSessions(prev => prev.map(s =>
        s.id === sessionId ? { ...s, isPolling: false } : s
      ));
    } else {
      startPolling(sessionId);
      setSessions(prev => prev.map(s =>
        s.id === sessionId ? { ...s, isPolling: true } : s
      ));
    }
  };

  const getStatusColor = (status: SessionStatus): string => {
    switch (status) {
      case 'Queued': return '#ffa500';
      case 'Active': return '#28a745';
      case 'Completed': return '#6c757d';
      case 'Inactive': return '#dc3545';
      default: return '#6c757d';
    }
  };

  return (
    <div className="card">
      <h2>Chat Simulator</h2>
      <div style={{ marginBottom: '1rem' }}>
        <button
          onClick={createSession}
          disabled={isCreating}
          className="btn-primary"
        >
          {isCreating ? 'Creating...' : 'Create New Chat Session'}
        </button>
        <button
          onClick={() => {
            for (let i = 0; i < 5; i++) {
              setTimeout(() => createSession(), i * 200);
            }
          }}
          disabled={isCreating}
          className="btn-secondary"
          style={{ marginLeft: '0.5rem' }}
        >
          Create 5 Sessions
        </button>
      </div>

      {error && (
        <div className="error-message">{error}</div>
      )}

      <div className="sessions-list">
        <h3>Active Sessions ({sessions.length})</h3>
        {sessions.length === 0 ? (
          <p className="text-muted">No active sessions. Click "Create New Chat Session" to start.</p>
        ) : (
          <table>
            <thead>
              <tr>
                <th>Session ID</th>
                <th>Status</th>
                <th>Queue Position</th>
                <th>Agent</th>
                <th>Polling</th>
                <th>Actions</th>
              </tr>
            </thead>
            <tbody>
              {sessions.map(session => (
                <tr key={session.id}>
                  <td title={session.id}>{session.id.substring(0, 8)}...</td>
                  <td>
                    <span
                      className="status-badge"
                      style={{ backgroundColor: getStatusColor(session.status) }}
                    >
                      {session.status}
                    </span>
                  </td>
                  <td>{session.status === 'Queued' ? session.queuePosition : '-'}</td>
                  <td>{session.assignedAgentId ? session.assignedAgentId.substring(0, 8) + '...' : '-'}</td>
                  <td>
                    <span className={session.isPolling ? 'polling-active' : 'polling-stopped'}>
                      {session.isPolling ? 'Active' : 'Stopped'}
                    </span>
                  </td>
                  <td>
                    <button
                      onClick={() => togglePolling(session.id, session.isPolling)}
                      className="btn-small"
                    >
                      {session.isPolling ? 'Stop' : 'Start'} Polling
                    </button>
                    <button
                      onClick={() => endSession(session.id)}
                      className="btn-small btn-danger"
                      style={{ marginLeft: '0.25rem' }}
                    >
                      End
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </div>
    </div>
  );
};
