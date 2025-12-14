# 💬 MiniChat - Real-time Global Chat System

![.NET](https://img.shields.io/badge/.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Blazor](https://img.shields.io/badge/Blazor-512BD4?style=for-the-badge&logo=blazor&logoColor=white)
![SignalR](https://img.shields.io/badge/SignalR-512BD4?style=for-the-badge&logo=signalr&logoColor=white)
![Docker](https://img.shields.io/badge/docker-%230db7ed.svg?style=for-the-badge&logo=docker&logoColor=white)

Một ứng dụng nhắn tin thời gian thực (Real-time Chat) cho phép nhiều người dùng trò chuyện cùng lúc, được xây dựng bằng **ASP.NET Core Blazor Server** kết hợp với **SignalR**. Dự án tích hợp các kỹ thuật xử lý đồng bộ trạng thái nâng cao giữa Server và Client.

![Demo Screenshot](wwwroot/demo.jpg)

## 🚀 Tính năng nổi bật (Key Features)

Dự án không chỉ là giao diện chat, mà còn tập trung vào xử lý **State Management** và **Security UX**:

* **⚡ Real-time Communication:**
    * Sử dụng **SignalR** để gửi/nhận tin nhắn tức thì không cần tải lại trang.
    * Hỗ trợ trò chuyện đa người dùng (Global Chat Room).
* **🔐 Quản lý Phiên (Session Management):**
    * **Auto-Persistence:** Giữ trạng thái đăng nhập khi F5 hoặc tắt trình duyệt (dùng `Blazored.LocalStorage`).
    * **🛡️ Cross-Tab Synchronization (Đồng bộ Tab):** Tính năng nâng cao sử dụng `Storage Event`. Khi người dùng đăng xuất ở một Tab, **tất cả các Tab khác sẽ tự động đăng xuất ngay lập tức** để bảo mật.
* **✨ Giao diện Hacker (Cyberpunk UI):**
    * Giao diện đăng nhập phong cách Terminal/Hacker.
    * **Auto-scroll:** Tự động cuộn xuống tin nhắn mới nhất bằng JavaScript Interop.
    * **Validation:** Kiểm tra dữ liệu đầu vào chặt chẽ trước khi gửi.
* **🐳 Docker Ready:**
    * Đã tối ưu hóa với `Dockerfile` để triển khai dễ dàng lên Render, Azure hoặc AWS.

## 🛠️ Công nghệ sử dụng (Tech Stack)

* **Framework:** ASP.NET Core Blazor Server (.NET 7/8).
* **Core:** C#, SignalR (Websocket).
* **Client-side:**
    * **JS Interop:** Gọi hàm JavaScript từ C# để xử lý DOM (`localStorage`, `scroll`, `window events`).
    * **Bootstrap 5:** Responsive design.
* **Deployment:** Docker (Linux Container).

## 📂 Cấu trúc dự án

```text
MiniChat/
├── Pages/
│   ├── Login.razor           # Trang đăng nhập (Hacker Style)
│   ├── ChatBox.razor         # Giao diện chat chính & Logic gửi nhận tin
│   └── _Host.cshtml          # Chứa Script "Điệp viên" lắng nghe sự kiện Logout
├── Services/
│   ├── ChatService.cs        # Singleton Service quản lý trạng thái Chat (Observer Pattern)
│   └── UserService.cs        # Scoped Service quản lý User hiện tại
├── wwwroot/
│   └── chat.js               # JavaScript Helper (Auto-scroll, ListenForLogout)
├── Dockerfile                # Cấu hình đóng gói Container
└── Program.cs                # Cấu hình Middleware (SignalR, LocalStorage)