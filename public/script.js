// WebSocket connection
let ws;
let username;
let role;
let typingTimeout;

// DOM elements
const loginScreen = document.getElementById('loginScreen');
const chatScreen = document.getElementById('chatScreen');
const loginForm = document.getElementById('loginForm');
const usernameInput = document.getElementById('usernameInput');
const roleSelect = document.getElementById('roleSelect');
const messagesContainer = document.getElementById('messagesContainer');
const messageInput = document.getElementById('messageInput');
const sendButton = document.getElementById('sendButton');
const currentUserSpan = document.getElementById('currentUser');
const userRoleSpan = document.getElementById('userRole');
const typingIndicator = document.getElementById('typingIndicator');

// Initialize WebSocket connection
function initWebSocket(onConnected) {
    const protocol = window.location.protocol === 'https:' ? 'wss:' : 'ws:';
    const wsUrl = `${protocol}//${window.location.host}`;
    
    ws = new WebSocket(wsUrl);

    ws.onopen = () => {
        console.log('Connected to chat server');
        if (onConnected) {
            onConnected();
        }
    };

    ws.onmessage = (event) => {
        const data = JSON.parse(event.data);
        handleMessage(data);
    };

    ws.onclose = () => {
        console.log('Disconnected from chat server');
        showSystemMessage('Connection lost. Please refresh the page.');
    };

    ws.onerror = (error) => {
        console.error('WebSocket error:', error);
    };
}

// Handle incoming messages
function handleMessage(data) {
    switch (data.type) {
        case 'connected':
            console.log('Connection acknowledged');
            break;
        case 'joined':
            console.log('Successfully joined chat');
            break;
        case 'message':
            displayMessage(data);
            break;
        case 'system':
            showSystemMessage(data.text);
            break;
        case 'typing':
            showTypingIndicator(data.username, data.isTyping);
            break;
    }
}

// Display a chat message
function displayMessage(data) {
    const messageDiv = document.createElement('div');
    messageDiv.className = 'message';
    
    // Check if this is our own message
    if (data.username === username) {
        messageDiv.classList.add('own');
    }

    const headerDiv = document.createElement('div');
    headerDiv.className = 'message-header';

    const usernameSpan = document.createElement('span');
    usernameSpan.className = 'message-username';
    usernameSpan.textContent = data.username;

    const roleSpan = document.createElement('span');
    roleSpan.className = `message-role ${data.role}`;
    roleSpan.textContent = data.role;

    const timestampSpan = document.createElement('span');
    timestampSpan.className = 'message-timestamp';
    timestampSpan.textContent = formatTime(data.timestamp);

    headerDiv.appendChild(usernameSpan);
    headerDiv.appendChild(roleSpan);
    headerDiv.appendChild(timestampSpan);

    const textDiv = document.createElement('div');
    textDiv.className = 'message-text';
    // Using textContent instead of innerHTML to prevent XSS attacks
    textDiv.textContent = data.text;

    messageDiv.appendChild(headerDiv);
    messageDiv.appendChild(textDiv);

    messagesContainer.appendChild(messageDiv);
    scrollToBottom();
}

// Show system message
function showSystemMessage(text) {
    const messageDiv = document.createElement('div');
    messageDiv.className = 'message system';

    const textDiv = document.createElement('div');
    textDiv.className = 'message-text';
    textDiv.textContent = text;

    messageDiv.appendChild(textDiv);
    messagesContainer.appendChild(messageDiv);
    scrollToBottom();
}

// Show typing indicator
function showTypingIndicator(typingUsername, isTyping) {
    if (typingUsername === username) return;

    if (isTyping) {
        typingIndicator.querySelector('span').textContent = `${typingUsername} is typing...`;
        typingIndicator.classList.remove('hidden');
    } else {
        typingIndicator.classList.add('hidden');
    }
}

// Send a message
function sendMessage() {
    const text = messageInput.value.trim();
    if (!text || !ws || ws.readyState !== WebSocket.OPEN) return;

    ws.send(JSON.stringify({
        type: 'message',
        text: text
    }));

    messageInput.value = '';
    sendTypingStatus(false);
}

// Send typing status
function sendTypingStatus(isTyping) {
    if (!ws || ws.readyState !== WebSocket.OPEN) return;

    ws.send(JSON.stringify({
        type: 'typing',
        isTyping: isTyping
    }));
}

// Handle login
loginForm.addEventListener('submit', (e) => {
    e.preventDefault();
    username = usernameInput.value.trim();
    role = roleSelect.value;

    if (!username) return;

    // Initialize WebSocket and wait for connection before joining
    initWebSocket(() => {
        // Send join message after connection is established
        ws.send(JSON.stringify({
            type: 'join',
            username: username,
            role: role
        }));

        // Update UI
        currentUserSpan.textContent = username;
        userRoleSpan.textContent = role;
        loginScreen.classList.add('hidden');
        chatScreen.classList.remove('hidden');
        messageInput.focus();
    });
});

// Handle send button click
sendButton.addEventListener('click', sendMessage);

// Handle Enter key in message input
messageInput.addEventListener('keypress', (e) => {
    if (e.key === 'Enter') {
        sendMessage();
    }
});

// Handle typing indicator
messageInput.addEventListener('input', () => {
    sendTypingStatus(true);

    // Clear previous timeout
    clearTimeout(typingTimeout);

    // Set timeout to send "stopped typing" after 1 second of inactivity
    typingTimeout = setTimeout(() => {
        sendTypingStatus(false);
    }, 1000);
});

// Utility functions
function formatTime(timestamp) {
    const date = new Date(timestamp);
    return date.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });
}

function scrollToBottom() {
    messagesContainer.scrollTop = messagesContainer.scrollHeight;
}
