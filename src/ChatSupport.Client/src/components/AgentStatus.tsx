import { useState, useEffect } from 'react';
import { statusApi } from '../services/api';
import type { AgentListResponse, AgentStatusResponse } from '../types';

interface AgentStatusProps {
  refreshTrigger: number;
}

export const AgentStatus = ({ refreshTrigger }: AgentStatusProps) => {
  const [agentData, setAgentData] = useState<AgentListResponse | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const fetchAgents = async () => {
    try {
      const data = await statusApi.getAgentStatus();
      setAgentData(data);
      setError(null);
    } catch {
      setError('Failed to fetch agent status');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchAgents();
    const interval = setInterval(fetchAgents, 2000);
    return () => clearInterval(interval);
  }, []);

  useEffect(() => {
    fetchAgents();
  }, [refreshTrigger]);

  if (loading) {
    return <div className="card"><p>Loading...</p></div>;
  }

  if (error) {
    return <div className="card error-message">{error}</div>;
  }

  const groupedAgents = agentData?.agents.reduce((acc, agent) => {
    if (!acc[agent.team]) {
      acc[agent.team] = [];
    }
    acc[agent.team].push(agent);
    return acc;
  }, {} as Record<string, AgentStatusResponse[]>) || {};

  const getSeniorityColor = (seniority: string): string => {
    switch (seniority) {
      case 'Junior': return '#17a2b8';
      case 'MidLevel': return '#28a745';
      case 'Senior': return '#ffc107';
      case 'TeamLead': return '#dc3545';
      default: return '#6c757d';
    }
  };

  return (
    <div className="card">
      <h2>Agent Status</h2>
      <div className="agent-header">
        <span>Current Shift: <strong>{agentData?.currentShiftTeam}</strong></span>
        {agentData?.isOverflowActive && (
          <span className="overflow-badge">Overflow Active</span>
        )}
      </div>

      {Object.entries(groupedAgents).map(([teamName, agents]) => (
        <div key={teamName} className="team-section">
          <h3 className="team-header">
            {teamName}
            {teamName === agentData?.currentShiftTeam && (
              <span className="active-team-badge">Active</span>
            )}
          </h3>
          <div className="agents-grid">
            {agents.map(agent => (
              <div
                key={agent.id}
                className={`agent-card ${agent.isAvailable ? '' : 'unavailable'} ${agent.isShiftEnding ? 'shift-ending' : ''}`}
              >
                <div className="agent-name">{agent.name}</div>
                <div className="agent-seniority">
                  <span
                    className="seniority-badge"
                    style={{ backgroundColor: getSeniorityColor(agent.seniority) }}
                  >
                    {agent.seniority}
                  </span>
                </div>
                <div className="agent-capacity">
                  <div className="capacity-text">
                    {agent.currentChatCount} / {agent.maxConcurrentChats}
                  </div>
                  <div className="capacity-bar">
                    <div
                      className="capacity-fill"
                      style={{
                        width: `${(agent.currentChatCount / agent.maxConcurrentChats) * 100}%`,
                        backgroundColor: agent.currentChatCount >= agent.maxConcurrentChats ? '#dc3545' : '#28a745'
                      }}
                    />
                  </div>
                </div>
                {agent.isShiftEnding && (
                  <div className="shift-ending-label">Shift Ending</div>
                )}
              </div>
            ))}
          </div>
        </div>
      ))}
    </div>
  );
};
