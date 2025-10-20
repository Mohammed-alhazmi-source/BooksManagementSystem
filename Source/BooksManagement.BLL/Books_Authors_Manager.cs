using BooksManagement.DAL;
using BooksManagement.Models;
using System.Data;

namespace BooksManagement.BLL
{
    public class Books_Authors_Manager : Book_Author_Model
    {
        enum enMode { Add = 1, Update = 2 };
        enMode Mode;

        public Books_Authors_Manager() : base()
        {
            Mode = enMode.Add;
        }

        private Books_Authors_Manager(long ID, long AuthorID, long BookID, bool Status)
            : base(ID,AuthorID, BookID, Status)
        {
            Mode = enMode.Update;
        }

        private long _GetAuthorIDByName()
        {
            //return Books_Authors_Repository.GetAuthorIDByName(this.AuthorName);
            return 1;
        }

        private long _GetBookIDByName()
        {
            //return Books_Authors_Repository.GetBookIDByName(this.BookName);
            return 1;
        }

        private bool _AddNew_BookAndAuthor()
        {
            //if (!Books_Authors_Repository.IsExistsBookIDAndAuthorID(AuthorID, BookID))
            this.ID = Books_Authors_Repository.AddNew_BookAndAuthor(this.AuthorID, this.BookID);

            return (this.ID != -1);
        }

        //private static Books_Authors_Manager FindByName(string SearchName)
        //{
        //    long ID = -1;
        //    long AuthorID = -1;
        //    long BookID = -1;
        //    bool Status = false;

        //    if (Books_Authors_Repository.FindByName(ref ID, ref AuthorID, ref BookID, ref Status, SearchName))
        //        return new Books_Authors_Manager(ID, AuthorID, BookID, Status);

        //    return null;
        //}


        private static Books_Authors_Manager FindByID(long ID)
        {
            long AuthorID = -1;
            long BookID = -1;
            bool Status = false;

            if (Books_Authors_Repository.FindByID(ID, ref AuthorID, ref BookID, ref Status))
                return new Books_Authors_Manager(ID, AuthorID, BookID, Status);

            return null;
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.Add: return _AddNew_BookAndAuthor();
                case enMode.Update: break;
            }

            return false;
        }

        public static DataTable GetAllBooks_Authors()
        {
            return Books_Authors_Repository.GetAllBooks_Authors();
        }

    }
}