namespace BooksManagement.Models
{
    public class AccountModel
    {
        public long AccountID { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public short Permission {  get; set; }

        protected AccountModel()
        {
            AccountID  = -1;
            UserName   = "";
            Password   = "";
            Permission = -1;
        }

        protected AccountModel(long accountID, string userName, string password, short permission)
        {
            AccountID = accountID;
            UserName = userName;
            Password = password;
            Permission = permission;
        }
    }    
}