namespace MiniChat.Models
{
    public class ChatMessage
    {
        public string UserName { get; set; }
        public string Message { get; set; }

        public string TimeNow {get; set;}
        
        public ChatMessage(string username, string message, string timeNow)
        {
            UserName = username;
            Message = message;
            TimeNow = timeNow;
        }
    }
}


