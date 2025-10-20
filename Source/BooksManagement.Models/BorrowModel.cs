using System;

namespace BooksManagement.Models
{
    public abstract class BorrowModel
    {    
        public long BorrowID { get; set; }
        public long BookCopyID { get; set; }
        public long UserID { get; set; }
        public DateTime BorrowingDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ActualReturnDate { get; set; }
        public bool BorrowStatus { get; set; }

        protected BorrowModel()
        {            
            BorrowID = -1;
            BookCopyID = -1;
            UserID = -1;
            BorrowingDate = DateTime.Now;
            DueDate = DateTime.Now;            
            BorrowStatus = true;
        }

        protected BorrowModel
            (                 long borrowId, long bookCopyID, long userID, 
                              DateTime borrowingDate, DateTime dueDate, 
                              DateTime? actualReturnDate, bool borrowStatus
            )
        {
            BorrowID = borrowId;
            BookCopyID = bookCopyID;
            UserID = userID;
            BorrowingDate = borrowingDate;
            DueDate = dueDate;
            ActualReturnDate = actualReturnDate;
            BorrowStatus = borrowStatus;
        }
    }
}