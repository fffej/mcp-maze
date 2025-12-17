class MazeRenderer {
    constructor(canvasId) {
        this.canvas = document.getElementById(canvasId);
        this.ctx = this.canvas.getContext('2d');
        this.mazeData = null;
        this.cellSize = 40;
        this.wallThickness = 3;

        this.colors = {
            background: '#FFFFFF',
            wall: '#333333',
            path: '#F5F5F5',
            start: '#4CAF50',
            goal: '#F44336',
            currentPosition: '#2196F3',
            trail: 'rgba(33, 150, 243, 0.3)',
            trailStroke: 'rgba(33, 150, 243, 0.6)'
        };
    }

    setMazeData(data) {
        this.mazeData = data;
        this.resizeCanvas();
        this.render();
    }

    resizeCanvas() {
        if (!this.mazeData) return;

        const width = this.mazeData.maze.width * this.cellSize;
        const height = this.mazeData.maze.height * this.cellSize;

        this.canvas.width = width;
        this.canvas.height = height;
    }

    render() {
        if (!this.mazeData) return;

        const ctx = this.ctx;
        const maze = this.mazeData.maze;

        ctx.fillStyle = this.colors.background;
        ctx.fillRect(0, 0, this.canvas.width, this.canvas.height);

        this.drawCells(maze.cells);

        if (this.mazeData.movementHistory && this.mazeData.movementHistory.length > 1) {
            this.drawTrail(this.mazeData.movementHistory);
        }

        this.drawSpecialCell(maze.start.x, maze.start.y, this.colors.start, 'S');
        this.drawSpecialCell(maze.goal.x, maze.goal.y, this.colors.goal, 'G');

        const pos = this.mazeData.position;
        this.drawCurrentPosition(pos.x, pos.y);
    }

    drawCells(cells) {
        const ctx = this.ctx;
        const cellSize = this.cellSize;
        const wallThickness = this.wallThickness;

        ctx.fillStyle = this.colors.path;
        cells.forEach(cell => {
            const x = cell.x * cellSize;
            const y = cell.y * cellSize;
            ctx.fillRect(x, y, cellSize, cellSize);
        });

        ctx.strokeStyle = this.colors.wall;
        ctx.lineWidth = wallThickness;
        ctx.lineCap = 'square';

        cells.forEach(cell => {
            const x = cell.x * cellSize;
            const y = cell.y * cellSize;

            ctx.beginPath();

            if (cell.northWall) {
                ctx.moveTo(x, y);
                ctx.lineTo(x + cellSize, y);
            }

            if (cell.southWall) {
                ctx.moveTo(x, y + cellSize);
                ctx.lineTo(x + cellSize, y + cellSize);
            }

            if (cell.westWall) {
                ctx.moveTo(x, y);
                ctx.lineTo(x, y + cellSize);
            }

            if (cell.eastWall) {
                ctx.moveTo(x + cellSize, y);
                ctx.lineTo(x + cellSize, y + cellSize);
            }

            ctx.stroke();
        });
    }

    drawTrail(history) {
        if (history.length < 2) return;

        const ctx = this.ctx;
        const cellSize = this.cellSize;
        const radius = cellSize * 0.15;

        ctx.fillStyle = this.colors.trail;
        for (let i = 0; i < history.length - 1; i++) {
            const pos = history[i];
            const centerX = pos.x * cellSize + cellSize / 2;
            const centerY = pos.y * cellSize + cellSize / 2;

            ctx.beginPath();
            ctx.arc(centerX, centerY, radius, 0, Math.PI * 2);
            ctx.fill();
        }

        ctx.strokeStyle = this.colors.trailStroke;
        ctx.lineWidth = 2;
        ctx.lineCap = 'round';
        ctx.lineJoin = 'round';

        ctx.beginPath();
        const start = history[0];
        ctx.moveTo(
            start.x * cellSize + cellSize / 2,
            start.y * cellSize + cellSize / 2
        );

        for (let i = 1; i < history.length; i++) {
            const pos = history[i];
            ctx.lineTo(
                pos.x * cellSize + cellSize / 2,
                pos.y * cellSize + cellSize / 2
            );
        }

        ctx.stroke();
    }

    drawSpecialCell(x, y, color, label) {
        const ctx = this.ctx;
        const cellSize = this.cellSize;
        const centerX = x * cellSize + cellSize / 2;
        const centerY = y * cellSize + cellSize / 2;
        const radius = cellSize * 0.3;

        ctx.fillStyle = color;
        ctx.beginPath();
        ctx.arc(centerX, centerY, radius, 0, Math.PI * 2);
        ctx.fill();

        ctx.fillStyle = '#FFFFFF';
        ctx.font = `bold ${cellSize * 0.4}px Arial`;
        ctx.textAlign = 'center';
        ctx.textBaseline = 'middle';
        ctx.fillText(label, centerX, centerY);
    }

    drawCurrentPosition(x, y) {
        const ctx = this.ctx;
        const cellSize = this.cellSize;
        const centerX = x * cellSize + cellSize / 2;
        const centerY = y * cellSize + cellSize / 2;
        const radius = cellSize * 0.35;

        ctx.fillStyle = this.colors.currentPosition;
        ctx.beginPath();
        ctx.arc(centerX, centerY, radius, 0, Math.PI * 2);
        ctx.fill();

        ctx.strokeStyle = '#FFFFFF';
        ctx.lineWidth = 3;
        ctx.stroke();
    }

    update(data) {
        this.mazeData = data;
        this.render();
    }
}

class MazeWebSocketClient {
    constructor(renderer) {
        this.renderer = renderer;
        this.ws = null;
        this.reconnectInterval = 3000;
        this.statusElement = document.getElementById('status');
        this.moveCountElement = document.getElementById('moveCount');
        this.goalStatusElement = document.getElementById('goalStatus');
        this.positionElement = document.getElementById('position');
    }

    connect() {
        const protocol = window.location.protocol === 'https:' ? 'wss:' : 'ws:';
        const wsUrl = `${protocol}//${window.location.host}/ws`;

        this.updateStatus('Connecting...', 'connecting');

        this.ws = new WebSocket(wsUrl);

        this.ws.onopen = () => {
            this.updateStatus('Connected', 'connected');
            console.log('WebSocket connected');
        };

        this.ws.onmessage = (event) => {
            try {
                const data = JSON.parse(event.data);
                this.handleMessage(data);
            } catch (error) {
                console.error('Error parsing message:', error);
            }
        };

        this.ws.onerror = (error) => {
            console.error('WebSocket error:', error);
            this.updateStatus('Error', 'error');
        };

        this.ws.onclose = () => {
            this.updateStatus('Disconnected', 'disconnected');
            console.log('WebSocket disconnected, attempting to reconnect...');
            setTimeout(() => this.connect(), this.reconnectInterval);
        };
    }

    handleMessage(data) {
        if (data.type === 'fullState') {
            this.renderer.setMazeData(data);
            this.updateStats(data);
        } else if (data.type === 'update') {
            const currentData = this.renderer.mazeData;
            if (currentData) {
                currentData.position = data.position;
                currentData.moveCount = data.moveCount;
                currentData.goalReached = data.goalReached;
                currentData.movementHistory = data.movementHistory;

                this.renderer.update(currentData);
                this.updateStats(currentData);
            }
        }
    }

    updateStats(data) {
        this.moveCountElement.textContent = data.moveCount;
        this.goalStatusElement.textContent = data.goalReached ? 'Yes!' : 'No';
        this.goalStatusElement.style.color = data.goalReached ? '#4CAF50' : '#666';
        this.positionElement.textContent = `(${data.position.x}, ${data.position.y})`;
    }

    updateStatus(text, statusClass) {
        this.statusElement.textContent = text;
        this.statusElement.className = `connection-status ${statusClass}`;
    }
}

document.addEventListener('DOMContentLoaded', () => {
    const renderer = new MazeRenderer('mazeCanvas');
    const client = new MazeWebSocketClient(renderer);
    client.connect();
});
