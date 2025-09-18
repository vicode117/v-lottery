# 抽奖程序设计文档

## 1. 项目概述

本项目旨在创建一个基于 Web 的抽奖应用程序。用户通过扫描二维码进入一个注册页面，系统会根据其设备信息生成一个唯一的抽奖码并存入数据库。管理员可以通过一个独立的抽奖页面，随机从所有参与者中抽取一名中奖者。此外，还提供一个远程控制页面，可以通过 SignalR 实时控制抽奖的开始。

## 2. 技术选型

-   **前端**: Vue 3 + Vite + Vuetify 3
-   **后端**: C# (ASP.NET Core Web API)
-   **数据库**: SQLite
-   **实时通信**: SignalR
-   **二维码生成**: 前端库 (e.g., `qrcode.vue`)

## 3. 项目结构

```
/v-lottery
|-- /backend
|   |-- v-lottery-api.csproj
|   |-- Controllers/
|   |-- Data/
|   |   |-- LotteryDbContext.cs
|   |   |-- Participant.cs
|   |-- Hubs/
|   |   |-- LotteryHub.cs
|   |-- Program.cs
|   |-- appsettings.json
|   |-- lottery.db  // SQLite 数据库文件
|-- /frontend
|   |-- /src
|   |   |-- /components
|   |   |-- /views
|   |   |   |-- QRCodePage.vue
|   |   |   |-- RegistrationPage.vue
|   |   |   |-- DrawingPage.vue
|   |   |   |-- RemoteControlPage.vue
|   |   |-- /router
|   |   |-- /services
|   |   |   |-- api.js
|   |   |   |-- signalr.js
|   |   |-- App.vue
|   |   |-- main.js
|   |-- package.json
|   |-- vite.config.js
|-- /documents
|   |-- DESIGN.md
|   |-- CHECKLIST.md
|-- .gitignore
```

## 4. 后端设计 (C# / ASP.NET Core)

### 4.1. 数据库模型

**`Participants` 表**

| 字段名             | 类型         | 描述                             |
| ------------------ | ------------ | -------------------------------- |
| `Id`               | `INTEGER`    | 主键, 自增 (用于抽奖的序号)    |
| `DeviceIdentifier` | `TEXT`       | 设备唯一标识符 (例如，`user-agent` + `IP` 的哈希值) |
| `LotteryCode`      | `TEXT`       | 生成的6位抽奖码                  |
| `Timestamp`        | `DATETIME`   | 注册时间                         |

### 4.2. API 端点

`[Route("api/[controller]")]`

-   **`POST /participants/register`**: 注册新参与者。
    -   **请求体**: `{ "deviceIdentifier": "unique_string" }`
    -   **逻辑**:
        1.  检查 `deviceIdentifier` 是否已存在。
        2.  如果存在，返回已有的 `LotteryCode`。
        3.  如果不存在，生成一个新的6位 `LotteryCode`，保存设备标识符、抽奖码和时间戳到数据库。
        4.  返回新的 `LotteryCode`。
    -   **响应**: `{ "lotteryCode": "XXXXXX" }`

-   **`GET /participants/count`**: 获取总参与人数。
    -   **逻辑**: 查询 `Participants` 表的总记录数 `n`。
    -   **响应**: `{ "count": n }`

-   **`GET /participants/winner/{drawNumber}`**: 根据抽奖号码获取中奖者信息。
    -   **参数**: `drawNumber` (int) - 范围在 1 到 n 之间的随机数。
    -   **逻辑**: 查询 `Participants` 表中 `Id` 为 `drawNumber` 的记录。
    -   **响应**: `{ "id": m, "lotteryCode": "XXXXXX", "timestamp": "..." }`

### 4.3. SignalR Hub

`LotteryHub` (`/lotteryHub`)

-   **用途**: 用于远程控制页面和抽奖页面之间的实时通信。
-   **服务端方法**:
    -   `StartDrawing()`: 由远程控制页面调用。此方法被调用后，会向所有连接到此 Hub 的客户端（主要是抽奖页面）广播一个 "StartDrawing" 事件。
-   **客户端事件 (由服务端触发)**:
    -   `ReceiveStartCommand`: 抽奖页面监听此事件。收到后，开始执行抽奖动画和逻辑。
    -   `AnnounceWinner`: 服务端在确定中奖者后，可以调用此方法将中奖者信息广播给所有客户端。

## 5. 前端设计 (Vue 3 / Vuetify 3)

### 5.1. 页面和路由

-   `/`: `QRCodePage.vue` - 二维码展示页。
-   `/register`: `RegistrationPage.vue` - 扫码后进入的注册页。
-   `/drawing`: `DrawingPage.vue` - 抽奖主页面。
-   `/remote`: `RemoteControlPage.vue` - 远程控制页。

### 5.2. 组件职责

-   **`QRCodePage.vue`**:
    -   生成并显示一个指向 `/register` 页面的二维码。
    -   包含一个按钮，点击后导航到 `/drawing` 页面。

-   **`RegistrationPage.vue`**:
    -   页面加载时，收集设备信息 (如 `User-Agent`) 生成一个唯一标识符。
    -   调用后端 `POST /api/participants/register` API。
    -   显示返回的6位抽奖码。

-   **`DrawingPage.vue`**:
    -   连接到 `LotteryHub` SignalR Hub。
    -   监听 `ReceiveStartCommand` 事件。
    -   收到事件后：
        1.  调用 `GET /api/participants/count` 获取总人数 `n`。
        2.  在客户端生成一个 1 到 `n` 之间的随机数 `m`。
        3.  （可选）显示一个快速滚动的数字动画。
        4.  动画结束后，调用 `GET /api/participants/winner/{m}` 获取中奖者信息。
        5.  在页面上醒目地展示中奖者的抽奖码。

-   **`RemoteControlPage.vue`**:
    -   连接到 `LotteryHub` SignalR Hub。
    -   提供一个 "开始抽奖" 按钮。
    -   点击按钮时，调用 Hub 的 `StartDrawing()` 方法。

### 5.3. 用户流程

1.  **管理员**: 在大屏幕上打开抽奖应用，浏览器访问 `/`，显示二维码页面。
2.  **参与者**: 使用手机扫描二维码，手机浏览器跳转到 `/register`。
3.  **注册页面**: 自动获取设备信息，向后端请求抽奖码，并显示在手机屏幕上。
4.  **管理员**:
    -   点击二维码页面的 "去抽奖" 按钮，页面跳转到 `/drawing`。
    -   同时，用手机打开 `/remote` 页面。
5.  **抽奖开始**: 管理员在手机上点击 "开始抽奖" 按钮。
6.  **抽奖页面**: 接收到 SignalR 推送的指令，开始抽奖动画，并最终从后端获取并显示中奖者信息。
