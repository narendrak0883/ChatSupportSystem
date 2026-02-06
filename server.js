const express = require('express');
const http = require('http');
const WebSocket = require('ws');
const path = require('path');
const crypto = require('crypto');

const app = express();
const server = http.createServer(app);
const wss = new WebSocket.Server({ server });

// Serve static files from public directory
app.use(express.static(path.join(__dirname, 'public')));

// Store active connections with user info
const clients = new Map();
let messageId = 0;

// Sanitize text input to prevent XSS
function sanitizeText(text) {
    if (typeof text !== 'string') return '';
    // Remove any HTML tags multiple times to handle nested tags
    let sanitized = text;
    let previousLength;
    do {
        previousLength = sanitized.length;
        sanitized = sanitized.replace(/<[^>]*>/g, '');
    } while (sanitized.length !== previousLength);
    
    // Also escape special characters
    sanitized = sanitized
        .replace(/&/g, '&amp;')
        .replace(/</g, '&lt;')
        .replace(/>/g, '&gt;')
        .replace(/"/g, '&quot;')
        .replace(/'/g, '&#x27;');
    
    // Limit length
    return sanitized.substring(0, 1000).trim();
}

// WebSocket connection handler
wss.on('connection', (ws) => {
    console.log('New client connected');
    
    // Generate unique client ID using crypto
    const clientId = crypto.randomUUID();
    clients.set(clientId, { ws, username: null, role: 'user' });

    // Send connection acknowledgment
    ws.send(JSON.stringify({
        type: 'connected',
        clientId: clientId,
        timestamp: new Date().toISOString()
    }));

    // Handle incoming messages
    ws.on('message', (data) => {
        try {
            const message = JSON.parse(data);
            console.log('Received message:', message);

            switch (message.type) {
                case 'join':
                    handleJoin(clientId, message);
                    break;
                case 'message':
                    handleMessage(clientId, message);
                    break;
                case 'typing':
                    handleTyping(clientId, message);
                    break;
                default:
                    console.log('Unknown message type:', message.type);
            }
        } catch (error) {
            console.error('Error processing message:', error);
        }
    });

    // Handle client disconnect
    ws.on('close', () => {
        const client = clients.get(clientId);
        if (client && client.username) {
            broadcastSystemMessage(`${client.username} has left the chat`);
        }
        clients.delete(clientId);
        console.log('Client disconnected');
    });

    // Handle errors
    ws.on('error', (error) => {
        console.error('WebSocket error:', error);
    });
});

// Handle user joining
function handleJoin(clientId, message) {
    const client = clients.get(clientId);
    if (client) {
        // Sanitize username
        client.username = sanitizeText(message.username) || `User${clientId.substring(0, 8)}`;
        client.role = message.role === 'agent' ? 'agent' : 'user';
        
        // Notify all clients about new user
        broadcastSystemMessage(`${client.username} has joined the chat`);
        
        // Send confirmation to joining user
        client.ws.send(JSON.stringify({
            type: 'joined',
            username: client.username,
            role: client.role,
            timestamp: new Date().toISOString()
        }));
    }
}

// Handle chat messages
function handleMessage(clientId, message) {
    const client = clients.get(clientId);
    if (!client || !client.username) {
        return;
    }

    // Sanitize message text
    const sanitizedText = sanitizeText(message.text);
    if (!sanitizedText) {
        return;
    }

    const chatMessage = {
        type: 'message',
        id: ++messageId,
        username: client.username,
        role: client.role,
        text: sanitizedText,
        timestamp: new Date().toISOString()
    };

    // Broadcast message to all connected clients
    broadcast(chatMessage);
}

// Handle typing indicator
function handleTyping(clientId, message) {
    const client = clients.get(clientId);
    if (!client || !client.username) {
        return;
    }

    const typingMessage = {
        type: 'typing',
        username: client.username,
        isTyping: message.isTyping
    };

    // Broadcast to all clients except sender
    broadcast(typingMessage, clientId);
}

// Broadcast system messages
function broadcastSystemMessage(text) {
    const systemMessage = {
        type: 'system',
        text: text,
        timestamp: new Date().toISOString()
    };
    broadcast(systemMessage);
}

// Broadcast to all connected clients
function broadcast(message, excludeClientId = null) {
    const messageStr = JSON.stringify(message);
    clients.forEach((client, id) => {
        if (id !== excludeClientId && client.ws.readyState === WebSocket.OPEN) {
            client.ws.send(messageStr);
        }
    });
}

// Start server
const PORT = process.env.PORT || 3000;
server.listen(PORT, () => {
    console.log(`Chat Support System is running on port ${PORT}`);
    console.log(`Open http://localhost:${PORT} in your browser`);
});
