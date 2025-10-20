namespace BooksManagement.Models
{
    public abstract class Book_Author_Model
    {      
        protected long ID { get; set; }
        public long AuthorID { get; set; }
        public long BookID { get; set; }
        protected bool Status { get; set; }

        protected Book_Author_Model() 
        {
            ID = -1;
            AuthorID = -1;
            BookID = -1;
            Status = true;
        }

        protected Book_Author_Model(long iD, long authorID, long bookID, bool status)
        {
            ID = iD;
            AuthorID = authorID;
            BookID = bookID;
            Status = status;
        }
    }
}