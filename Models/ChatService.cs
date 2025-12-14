using MiniChat.Models;

namespace MiniChat.Services
{
    public class ChatService
    {
        // ds chứa đối tượng tin nhắn
        public List<ChatMessage> Messages = new List<ChatMessage>();
        //ds chứa các hàm refresh giao diện của mỗi user
        public event Action? OnChange;

        //hàm gửi tin nhắn
        public void SendMessage(string user, string message, string time)
        {
            //thêm tin nhắn vào biến singleton
            Messages.Add(new ChatMessage(user, message, time));
            //gọi hàm thông báo thay đổi
            NotifyStateChanged();
        }

        //hàm thông báo thay đổi kích hoạt toàn bộ refreshUI để giao diện của toàn bộ người dùng được cập nhật cùng lúc
        public void NotifyStateChanged()
        {
            OnChange?.Invoke();
        }

        public string getUserNameSentLastMessage()
        {
            if (Messages.Any())
            {
                return Messages.Last().UserName;
            }
            return "";
        }
    }
}
