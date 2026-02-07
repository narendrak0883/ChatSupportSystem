import { useState, useCallback } from 'react';
import { ChatSimulator } from './components/ChatSimulator';
import { QueueStatus } from './components/QueueStatus';
import { AgentStatus } from './components/AgentStatus';
import { setApiBaseUrl } from './services/api';
import './App.css';

// Get API URL from environment variable or use default
const DEFAULT_API_URL = import.meta.env.VITE_API_URL || 'https://localhost:7001/api';

function App() {
  const [refreshTrigger, setRefreshTrigger] = useState(0);
  const [apiUrl, setApiUrl] = useState(DEFAULT_API_URL);

  const handleSessionChange = useCallback(() => {
    setRefreshTrigger(prev => prev + 1);
  }, []);

  const handleApiUrlChange = (url: string) => {
    setApiUrl(url);
    setApiBaseUrl(url);
  };

  return (
    <div className="app">
      <header className="app-header">
        <h1>Chat Support Queue Management System</h1>
        <div className="api-config">
          <label htmlFor="api-url-input">API URL:</label>
          <input
            id="api-url-input"
            type="text"
            value={apiUrl}
            onChange={(e) => handleApiUrlChange(e.target.value)}
            placeholder="https://localhost:7001/api"
          />
        </div>
      </header>

      <main className="app-main">
        <div className="main-grid">
          <div className="left-panel">
            <ChatSimulator onSessionChange={handleSessionChange} />
          </div>
          <div className="right-panel">
            <QueueStatus refreshTrigger={refreshTrigger} />
            <AgentStatus refreshTrigger={refreshTrigger} />
          </div>
        </div>
      </main>

      <footer className="app-footer">
        <p>Chat Support Queue System - Hackathon Demo</p>
      </footer>
    </div>
  );
}

export default App;
