using BooksManagement.Models;
using BooksManagement.DAL;
using System;
using System.Data;
using System.Collections.Generic;

namespace BooksManagement.BLL
{
    public class BooksManager : BookModel
    {
        public enum enMode { Add = 1, Update = 2};
        public enMode Mode;

        public BooksManager () : base()
        {
            Mode = enMode.Add;
        }

        private BooksManager
            (
                long bookID, string title, string iSBN, DateTime publisher, string bookImagePath,
                int categoryID, string additionalDetails,bool bookStatus
            ) 
            : base(bookID,title,iSBN,publisher,bookImagePath,categoryID,additionalDetails,bookStatus)
        {
            Mode = enMode.Update;
        }

        public static BooksManager FindByID(long BookID)
        {
            string Title = string.Empty;
            string ISBN = string.Empty;
            DateTime Publisher = DateTime.Now;
            string BookImagePath = string.Empty;
            int CategoryID = -1;
            string AdditionalDetails = string.Empty;
            bool BookStatus = false;

            bool IsFind = BooksRepository.FindByID
                                                    (
                                                      BookID, ref Title, ref ISBN, ref Publisher,
                                                      ref BookImagePath, ref CategoryID,
                                                      ref AdditionalDetails, ref BookStatus
                                                     );

            if (IsFind)
                return new BooksManager(BookID, Title, ISBN, Publisher, BookImagePath, CategoryID,
                                        AdditionalDetails, BookStatus
                                        );

            return null;
        }

        public static BooksManager FindByTitle(string  Title)
        {
            long BookID = -1;
            string ISBN = string.Empty;
            DateTime Publisher = DateTime.Now;
            string BookImagePath = string.Empty;
            int CategoryID = -1;
            string AdditionalDetails = string.Empty;
            bool BookStatus = false;

            bool IsFind = BooksRepository.FindByTitle
                                                    (
                                                      ref BookID, Title, ref ISBN, ref Publisher,
                                                      ref BookImagePath, ref CategoryID,
                                                      ref AdditionalDetails, ref BookStatus
                                                    );

            if (IsFind)
                return new BooksManager(BookID, Title, ISBN, Publisher, BookImagePath, CategoryID,
                                        AdditionalDetails, BookStatus
                                        );

            return null;
        }

        private bool _AddNewBook()
        {
            this.BookID = BooksRepository.AddNewBook(this.Title, this.ISBN, this.Publisher,
                                                     this.BookImagePath, this.CategoryID,
                                                     this.AdditionalDetails, this.BookStatus
                                                     );

            return (this.BookID != -1);
        }

        private bool _Update()
        {
            return BooksRepository.Update(this.BookID,this.Title, this.ISBN, this.Publisher, 
                                          this.BookImagePath, this.CategoryID, this.AdditionalDetails,
                                          this.BookStatus);   
        }

        public static bool Delete(long BookID)
        {
            return BooksRepository.Delete(BookID);
        }

        public static bool ActiveBook(long BookID)
        {
            return BooksRepository.ActiveBook(BookID);
        }

        public static bool IsExistsAndActiveBook(long BookID)
        {
            return BooksRepository.IsExistsAndActiveBook(BookID);
        }

        public static bool IsExistsAndInActiveBook(long BookID)
        {
            return BooksRepository.IsExistsAndInActiveBook(BookID);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.Add:
                    return _AddNewBook();
                case enMode.Update:
                    return _Update();
            }

            return false;
        }

        public static DataTable GetAllBooks()
        {
            return BooksRepository.GetAllBooks();
        }

        public static long GetBookIDLastInserted()
        {
            return BooksRepository.GetBookIDLastInserted();
        }

        public static List<string> GetBooksNames()
        {
            return BooksRepository.GetBooksNames();
        }

        public static List<string> GetAllBooksNames()
        {
            return BooksRepository.GetAllBooksNames();
        }

        public static DataTable GetAllActiveBooks()
        {
            return BooksRepository.GetAllActiveBooks();
        }

        public static DataTable GetAllInActiveBooks()
        {
            return BooksRepository.GetAllInActiveBooks();
        }

        public static int GetBooksCount()
        {
            return BooksRepository.GetBooksCount();
        }

        public static List<string> GetBookAuthorsNames(string Title)
        {
            return BooksRepository.GetBookAuthorsNames(Title);
        }

        ~BooksManager() { }
    }
}