using BooksManagement.DAL;
using BooksManagement.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BooksManagement.BLL
{
    public class ErrorsManager : ErrorModel
    {
        enum enMode { Add = 1};
        enMode Mode;

        public ErrorsManager() : base() => Mode = enMode.Add;

        private bool _AddNewError()
        {
            this.ErrorID = ErrorsRepository.AddNewError(this.TableName, this.MessageError, 
                                                        this.ErrorDateTime, this.StackTrace);

            return (this.ErrorID != -1);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.Add: return _AddNewError();
            }

            return false;  
        }
    }
}
