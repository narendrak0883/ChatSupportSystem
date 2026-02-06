import { useState, useEffect } from 'react';
import { statusApi } from '../services/api';
import type { QueueStatusResponse, ShiftStatusResponse } from '../types';

interface QueueStatusProps {
  refreshTrigger: number;
}

export const QueueStatus = ({ refreshTrigger }: QueueStatusProps) => {
  const [queueStatus, setQueueStatus] = useState<QueueStatusResponse | null>(null);
  const [shiftStatus, setShiftStatus] = useState<ShiftStatusResponse | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [isSimulated, setIsSimulated] = useState(false);
  const [simulationSpeed, setSimulationSpeed] = useState(60);

  const fetchStatus = async () => {
    try {
      const [queue, shift] = await Promise.all([
        statusApi.getQueueStatus(),
        statusApi.getShiftStatus(),
      ]);
      setQueueStatus(queue);
      setShiftStatus(shift);
      setIsSimulated(shift.isSimulatedTime);
      setError(null);
    } catch {
      setError('Failed to fetch status');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchStatus();
    const interval = setInterval(fetchStatus, 2000);
    return () => clearInterval(interval);
  }, []);

  useEffect(() => {
    fetchStatus();
  }, [refreshTrigger]);

  const handleOverflowToggle = async () => {
    try {
      if (queueStatus?.isOverflowActive) {
        await statusApi.deactivateOverflow();
      } else {
        await statusApi.activateOverflow();
      }
      fetchStatus();
    } catch {
      setError('Failed to toggle overflow');
    }
  };

  const handleTimeToggle = async () => {
    try {
      const newIsSimulated = !isSimulated;
      await statusApi.setTimeSettings({
        isSimulatedMode: newIsSimulated,
        simulationSpeed: simulationSpeed,
      });
      setIsSimulated(newIsSimulated);
      fetchStatus();
    } catch {
      setError('Failed to toggle time mode');
    }
  };

  const handleSpeedChange = async (speed: number) => {
    try {
      setSimulationSpeed(speed);
      if (isSimulated) {
        await statusApi.setTimeSettings({
          isSimulatedMode: true,
          simulationSpeed: speed,
        });
        fetchStatus();
      }
    } catch {
      setError('Failed to change speed');
    }
  };

  if (loading) {
    return <div className="card"><p>Loading...</p></div>;
  }

  if (error) {
    return <div className="card error-message">{error}</div>;
  }

  const queuePercentage = queueStatus
    ? (queueStatus.currentQueueLength / queueStatus.maxQueueLength) * 100
    : 0;

  const capacityPercentage = queueStatus
    ? (queueStatus.usedCapacity / queueStatus.totalCapacity) * 100
    : 0;

  return (
    <div className="card">
      <h2>Queue & Shift Status</h2>

      <div className="time-control">
        <h3>Time Mode</h3>
        <div className="time-toggle-container">
          <label className="toggle-switch">
            <input
              type="checkbox"
              checked={isSimulated}
              onChange={handleTimeToggle}
            />
            <span className="toggle-slider"></span>
          </label>
          <span className="toggle-label">
            {isSimulated ? 'Simulated (Fast Forward)' : 'Real-time'}
          </span>
        </div>
        {isSimulated && (
          <div className="speed-selector">
            <label>Speed: 1 min = </label>
            <select
              value={simulationSpeed}
              onChange={(e) => handleSpeedChange(Number(e.target.value))}
            >
              <option value={10}>10 min (x10)</option>
              <option value={30}>30 min (x30)</option>
              <option value={60}>1 hour (x60)</option>
              <option value={120}>2 hours (x120)</option>
              <option value={480}>8 hours (x480)</option>
            </select>
          </div>
        )}
        {shiftStatus && (
          <div className="time-display">
            <span className={isSimulated ? 'simulated-time' : ''}>
              {isSimulated ? '⏩ ' : '🕐 '}
              Simulated: <strong>{shiftStatus.currentTime}</strong>
            </span>
            {isSimulated && (
              <span className="real-time-small">
                (Real: {shiftStatus.realTime})
              </span>
            )}
          </div>
        )}
      </div>

      {shiftStatus && (
        <div className="shift-info">
          <h3>Current Shift</h3>
          <div className="info-grid">
            <div className="info-item">
              <label>Active Team</label>
              <span className="value">{shiftStatus.currentTeam}</span>
            </div>
            <div className="info-item">
              <label>Shift Hours</label>
              <span className="value">{shiftStatus.shiftStart} - {shiftStatus.shiftEnd}</span>
            </div>
            <div className="info-item">
              <label>Next Team</label>
              <span className="value">{shiftStatus.nextTeam}</span>
            </div>
            <div className="info-item">
              <label>Time Until Change</label>
              <span className="value">{shiftStatus.timeUntilShiftChange}</span>
            </div>
          </div>
        </div>
      )}

      {queueStatus && (
        <div className="queue-info">
          <h3>Queue Status</h3>
          <div className="info-grid">
            <div className="info-item">
              <label>Main Queue</label>
              <span className="value">{queueStatus.currentQueueLength} / {queueStatus.maxQueueLength}</span>
            </div>
            <div className="info-item full-width">
              <div className="progress-bar">
                <div
                  className="progress-fill"
                  style={{
                    width: `${Math.min(queuePercentage, 100)}%`,
                    backgroundColor: queuePercentage > 80 ? '#dc3545' : queuePercentage > 50 ? '#ffa500' : '#28a745'
                  }}
                />
              </div>
            </div>
            <div className="info-item">
              <label>Capacity Used</label>
              <span className="value">{queueStatus.usedCapacity} / {queueStatus.totalCapacity}</span>
            </div>
            <div className="info-item full-width">
              <div className="progress-bar">
                <div
                  className="progress-fill"
                  style={{
                    width: `${Math.min(capacityPercentage, 100)}%`,
                    backgroundColor: capacityPercentage > 80 ? '#dc3545' : capacityPercentage > 50 ? '#ffa500' : '#28a745'
                  }}
                />
              </div>
            </div>
            <div className="info-item">
              <label>Available Capacity</label>
              <span className="value">{queueStatus.availableCapacity}</span>
            </div>
            <div className="info-item">
              <label>Overflow Active</label>
              <span className={`value ${queueStatus.isOverflowActive ? 'text-success' : 'text-muted'}`}>
                {queueStatus.isOverflowActive ? 'Yes' : 'No'}
              </span>
            </div>
            {queueStatus.isOverflowActive && (
              <div className="info-item">
                <label>Overflow Queue</label>
                <span className="value">{queueStatus.overflowQueueLength} / {queueStatus.overflowMaxQueueLength}</span>
              </div>
            )}
          </div>
          <button
            onClick={handleOverflowToggle}
            className={queueStatus.isOverflowActive ? 'btn-danger' : 'btn-secondary'}
            style={{ marginTop: '1rem' }}
          >
            {queueStatus.isOverflowActive ? 'Deactivate Overflow' : 'Activate Overflow'}
          </button>
        </div>
      )}
    </div>
  );
};
