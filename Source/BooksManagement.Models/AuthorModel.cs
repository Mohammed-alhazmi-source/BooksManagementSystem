namespace BooksManagement.Models
{
    public abstract class AuthorModel
    {
        public long AuthorID { get; set; }
        public string AuthorName { get; set; }
        public string Phone {  get; set; }
        public string Email { get; set; }
        public bool AuthorStatus { get; set; }

        public AuthorModel() 
        {
            AuthorID = -1;
            AuthorName = string.Empty;
            Phone = string.Empty;
            Email = string.Empty;
            AuthorStatus = true;
        }

        protected AuthorModel(long authorID, string authorName, string phone, string email, bool authorStatus)
        {
            AuthorID = authorID;
            AuthorName = authorName;
            Phone = phone;
            Email = email;
            AuthorStatus = authorStatus;
        }        
    }
}