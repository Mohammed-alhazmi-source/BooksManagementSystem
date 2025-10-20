using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BooksManagement.Models
{
    public abstract class BookCopyModel
    {
        public long BookCopyID { get; set; }
        public long BookID { get; set; }
        public bool BookCopyStatus { get; set; }
        public bool RecordStatus { get; set; }


        protected BookCopyModel()
        {
            BookCopyID = -1;
            BookID = -1;
            BookCopyStatus = true;
            RecordStatus = true;
        }

        protected BookCopyModel(long bookCopyID, long bookID, bool bookCopyStatus, bool recordStatus)
        {
            BookCopyID = bookCopyID;
            BookID = bookID;
            BookCopyStatus = bookCopyStatus;
            RecordStatus = recordStatus;
        }
    }
}