namespace BooksManagement.Models
{
    public abstract class UserModel
    {
        public long UserID { get; set; }
        public string UserName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public bool UserStatus { get; set; }

        protected UserModel()
        {
            UserID = -1;
            UserName = string.Empty;
            Phone = string.Empty;
            Email = string.Empty;
            UserStatus = true;
        }

        protected UserModel(long userID, string userName, string phone, string email, bool userStatus)
        {
            UserID = userID;
            UserName = userName;
            Phone = phone;
            Email = email;
            UserStatus = userStatus;
        }
    }
}