    
namespace MiniChat.Models
{
    public class User
    {
        public string FullName {get; set;} = "";
        public string UserName { get; set; } = "";
        public string Password { get; set; } = "";
        public string Avatar {get; set;} = "";

        public User() { }
        public User(string fullname, string username, string password, string avatar)
        {
            FullName = fullname;
            UserName = username;
            Password = password;
            Avatar = avatar;
        }

        //hàm kiểm tra thông tin đăng nhập có chính xác hay không
        public bool IsValidLogin(string user, string pass)
        {
            return UserName.Equals(user) && Password.Equals(pass);
        }

        //hàm kiểm tra người dùng đã đăng nhập hay chưa
        public bool IsLoggedIn()
        {
            return !(string.IsNullOrEmpty(UserName));
        }


        public void copyData(User u)
        {
            this.FullName = u.FullName;
            this.UserName = u.UserName;
            this.Password = u.Password;
            this.Avatar = u.Avatar;
        }

    }
}