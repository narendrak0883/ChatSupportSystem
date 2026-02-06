# Chat Support System

A real-time chat support system built with Node.js, Express, and WebSocket. This application enables live communication between customers and support agents.

## Features

- **Real-time messaging** using WebSocket technology
- **Multi-user support** - Multiple users can chat simultaneously
- **Role-based identification** - Distinguish between customers and support agents
- **Typing indicators** - See when someone is typing
- **System notifications** - Get notified when users join or leave
- **Modern UI** - Clean and responsive interface
- **Message timestamps** - Track when messages were sent

## Prerequisites

- Node.js (v12 or higher)
- npm (Node Package Manager)

## Installation

1. Clone the repository:
```bash
git clone https://github.com/narendrak0883/ChatSupportSystem.git
cd ChatSupportSystem
```

2. Install dependencies:
```bash
npm install
```

## Usage

1. Start the server:
```bash
npm start
```

2. Open your browser and navigate to:
```
http://localhost:3000
```

3. Enter your name and select your role (Customer or Support Agent), then click "Join Chat"

4. Start chatting! You can open multiple browser tabs/windows to simulate multiple users.

## Configuration

The server runs on port 3000 by default. You can change this by setting the PORT environment variable:

```bash
PORT=8080 npm start
```

## Project Structure

```
ChatSupportSystem/
├── server.js           # Backend WebSocket server
├── package.json        # Project dependencies
├── public/             # Frontend files
│   ├── index.html      # Main HTML page
│   ├── style.css       # Styling
│   └── script.js       # Client-side JavaScript
└── README.md           # Documentation
```

## How It Works

1. **Backend (server.js)**:
   - Creates an Express server to serve static files
   - Sets up a WebSocket server for real-time communication
   - Manages client connections and message routing
   - Handles user join/leave notifications

2. **Frontend**:
   - HTML provides the chat interface structure
   - CSS creates an attractive and responsive design
   - JavaScript handles WebSocket communication and UI updates

## Technologies Used

- **Node.js** - JavaScript runtime
- **Express** - Web application framework
- **ws** - WebSocket library for real-time communication
- **HTML/CSS/JavaScript** - Frontend technologies

## License

MIT