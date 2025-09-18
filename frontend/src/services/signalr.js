import * as signalR from "@microsoft/signalr";

const URL = "https://localhost:7123/lotteryHub"; // Or your deployed URL

class SignalRService {
    constructor() {
        this.connection = new signalR.HubConnectionBuilder()
            .withUrl(URL)
            .withAutomaticReconnect()
            .build();
    }

    startConnection() {
        if (this.connection.state === signalR.HubConnectionState.Disconnected) {
            return this.connection.start();
        }
        return Promise.resolve();
    }

    stopConnection() {
        if (this.connection.state === signalR.HubConnectionState.Connected) {
            return this.connection.stop();
        }
        return Promise.resolve();
    }

    onStartDrawing(callback) {
        this.connection.on("ReceiveStartCommand", callback);
    }
    
    offStartDrawing() {
        this.connection.off("ReceiveStartCommand");
    }
    
    invokeStartDrawing() {
        return this.connection.invoke("StartDrawing");
    }
}

export default new SignalRService();
