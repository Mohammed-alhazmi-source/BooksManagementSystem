using BooksManagement.Models;
using BooksManagement.DAL;
using System.Data;
using System.Collections.Generic;

namespace BooksManagement.BLL
{
    public class BookCopiesManager : BookCopyModel
    {
        enum enMode { Add = 1, Update = 2 };
        enMode Mode;

        public BookCopiesManager() : base()
        {
            Mode = enMode.Add;
        }

        private BookCopiesManager(long BookCopyID, long BookID, bool BookCopyStatus, bool RecordStatus)
            : base(BookCopyID, BookID, BookCopyStatus, RecordStatus)
        {
            Mode = enMode.Update;
        }

        //public static BookCopiesManager FindByName(string BookName)
        //{
        //    long BookCopyID = -1;
        //    bool BookCopyStatus = false;
        //    bool RecordStatus = false;

        //    if (BookCopiesRepository.FindByName(ref BookCopyID, BookName, ref BookCopyStatus,
        //                                        ref RecordStatus))
        //        return new BookCopiesManager(BookCopyID, BookName, BookCopyStatus, RecordStatus);

        //    return null;
        //}

        public static BookCopiesManager FindByID(long BookCopyID)
        {
            long BookID = -1;
            bool BookCopyStatus = false;
            bool RecordStatus = false;

            if (BookCopiesRepository.FindByID(BookCopyID, ref BookID, ref BookCopyStatus,
                                                ref RecordStatus))
                return new BookCopiesManager(BookCopyID, BookID, BookCopyStatus, RecordStatus);

            return null;
        }

        private bool _AddNewBookCopy(int BookCopiesNumber = 1)
        {
            bool Success = true;
            for (int Counter = 1; Counter <= BookCopiesNumber; Counter++)
            {
                BookCopyID = BookCopiesRepository.AddNewBookCopy(BookID, BookCopyStatus, RecordStatus);

                if(BookCopyID == -1)
                {
                    Success = false;
                    return Success;
                }
            }
            return Success;
        }

        private bool _Update()
        {
            return BookCopiesRepository.Update(this.BookCopyID, this.BookCopyStatus, this.RecordStatus);
        }

        public static bool Delete(long BookCopyID)
        {
            return BookCopiesRepository.Delete(BookCopyID);
        }

        public static bool IsExistsBy(long BookCopyID)
        {
            return BookCopiesRepository.IsExistsBy(BookCopyID);
        }

        public static bool ActiveBookCopy(long BookCopyID)
        {
            return BookCopiesRepository.ActiveBookCopy(BookCopyID);
        }

        public static DataTable GetAllActiveBookCopies()
        {
            return BookCopiesRepository.GetAllActiveBookCopies();
        }

        public static DataTable GetAllInActiveBookCopies()
        {
            return BookCopiesRepository.GetAllInActiveBookCopies();
        }

        public static List<long> GetAllCopiesActiveForBook(long BookID)
        {
            return BookCopiesRepository.GetAllCopiesActiveForBook(BookID);
        }

        public static List<long> GetAllCopiesForBook(long BookID)
        {
            return BookCopiesRepository.GetAllCopiesForBook(BookID);
        }

        public bool Save(int BookCopiesNumber = 1)
        {
            switch (Mode)
            {
                case enMode.Add:    return _AddNewBookCopy(BookCopiesNumber);
                case enMode.Update: return _Update();
            }

            return false;
        }

        public static DataTable GetBooksCopiesFreeSpace()
        {
            return BookCopiesRepository.GetBooksCopiesFreeSpace();
        }

        public static DataTable GetBooksCopiesBorrowed()
        {
            return BookCopiesRepository.GetBooksCopiesBorrowed();
        }

        public static DataTable GetBooksCopiesTheLate()
        {
            return BookCopiesRepository.GetBooksCopiesTheLate();
        }

        public static DataTable GetBookCopyMaxReservation()
        {
            return BookCopiesRepository.GetBookCopyMaxReservation();
        }

        public static DataTable GetBookCopyMinReservation()
        {
            return BookCopiesRepository.GetBookCopyMinReservation();
        }

        public static DataTable GetBookCopiesMax()
        {
            return BookCopiesRepository.GetBookCopiesMax();
        }

        public static DataTable GetBookCopiesMin()
        {
            return BookCopiesRepository.GetBookCopiesMin();
        }

        ~BookCopiesManager() { }
    }
}