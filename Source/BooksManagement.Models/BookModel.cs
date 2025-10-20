using System;

namespace BooksManagement.Models
{
    public abstract class BookModel
    {
        public long BookID { get; set; }
        public string Title { get; set; }
        public string ISBN { get; set; }
        public DateTime Publisher { get; set; } = DateTime.Now;
        public string BookImagePath { get; set; }
        public int CategoryID { get; set; }
        public string AdditionalDetails { get; set; }
        public bool BookStatus { get; set; }

        public BookModel()
        {
            BookID = -1;
            Title = string.Empty;
            ISBN = string.Empty;
            Publisher = DateTime.Now;
            BookImagePath = string.Empty;
            CategoryID = -1;
            AdditionalDetails = string.Empty;
            BookStatus = true;
        }

        protected BookModel(
                                long bookID, 
                                string title, 
                                string iSBN, 
                                DateTime publisher, 
                                string bookImagePath, 
                                int categoryID, 
                                string additionalDetails, 
                                bool bookStatus
                            )
        {
            BookID = bookID;
            Title = title;
            ISBN = iSBN;
            Publisher = publisher;
            BookImagePath = bookImagePath;
            CategoryID = categoryID;
            AdditionalDetails = additionalDetails;
            BookStatus = bookStatus;
        }
    }
}