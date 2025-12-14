

namespace MiniChat.Models
{
    public class UserManagement
    {
        List<User> UserList = new List<User>{
            new User("Gia Huy","huytg", "031006", "huytg.jpg"),
            new User("Tài Lợi","loint", "120405", "loint.jpg"),
            new User("Nhất Huy","huydn", "240505", "huydn.jpg")
        };

        public User SearchUserAccount(string username, string password)
        {
            return UserList?.FirstOrDefault(u => u.IsValidLogin(username, password));
        }


        public string getAvatarByUserName(string username)
        {
            return UserList.FirstOrDefault(u => u.UserName.Equals(username)).Avatar;
        }
    }
}