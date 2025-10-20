using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BooksManagement.BLL;

namespace Tests
{
    internal class Program
    {
        //static void TestSettings(short ID)
        //{
        //    SettingsManager settings = SettingsManager.Find(ID);

        //    if (settings != null)
        //        Console.WriteLine("Fined Setting ID " + ID);

        //    else Console.WriteLine("Not Found Setting ID " + ID);
        //}
        //static void TestUpdateSetting(short ID)
        //{
        //    SettingsManager settings = SettingsManager.Find(ID);

        //    if (settings != null)
        //    {
        //        settings.DefaultDaysToBorrow = 3;
        //        settings.DefaultPricePreDay = 100m;

        //        if (settings.Save())
        //        {
        //            Console.WriteLine("Updated Successfully");
        //        }
        //        else
        //        {
        //            Console.WriteLine("Update Failed");
        //        }
        //    }
        //    else
        //        Console.WriteLine("Setting ID Not Found");
        //}

        //static void TestFindCategoryByID(int ID)
        //{
        //    CategoriesManager categories = CategoriesManager.FindByID(ID);

        //    if (categories != null)
        //        Console.WriteLine("Fined Category");
        //    else
        //        Console.WriteLine("Not Found Category");
        //}
        //static void TestFindCategoryByName(string Name)
        //{
        //    CategoriesManager categories = CategoriesManager.FindByName(Name);

        //    if (categories != null)
        //        Console.WriteLine("Fined Category");
        //    else
        //        Console.WriteLine("Not Found Category");
        //}

        //static void TestAddNewCategory()
        //{
        //    CategoriesManager category = new CategoriesManager();
        //    category.CategoryName = "Programming";

        //    if (category.Save())
        //        Console.WriteLine("Added Successfully");
        //    else
        //        Console.WriteLine("Added Failed");
        //}

        //static void TestCategoryIsExists(int ID)
        //{
        //    if (CategoriesManager.IsExistsAndActiveCategory(ID))
        //        Console.WriteLine($"ID {ID} Is Exists");

        //    else
        //        Console.WriteLine($"ID {ID} Is Not Exists");
        //}

        //static void TestDeleteCategory(int ID)
        //{
        //    if (CategoriesManager.IsExistsAndActiveCategory(ID) &&
        //        !CategoriesManager.IsExistsAndInActiveCategory(ID))
        //    {
        //        if (CategoriesManager.Delete(ID))
        //            Console.WriteLine("Deleted Successfully");
        //        else
        //            Console.WriteLine("Deleted Failed");
        //    }

        //    else if (!CategoriesManager.IsExistsAndActiveCategory(ID) &&
        //              CategoriesManager.IsExistsAndInActiveCategory(ID))
        //    {
        //        if (CategoriesManager.ActiveCategory(ID))
        //            Console.WriteLine("Activating Successfully");
        //        else
        //            Console.WriteLine("Activating Failed");
        //    }

        //    else
        //        Console.WriteLine($"This Category ID {ID} Not Found");
        //}

        //static void TestGetAllActiveCategories()
        //{
        //    DataTable dt = CategoriesManager.GetAllActiveCategories();

        //    DataView dataView = dt.DefaultView;
        //    if (dt.Rows.Count > 0)
        //    {
        //        for (short i = 0; i < dataView.Count; i++)
        //        {
        //            Console.Write(dataView[i][0]);
        //            Console.Write(dataView[i][1]);
        //        }
        //    }
        //    else
        //        Console.WriteLine("Is Not Categories");
        //}


        //static void TestGetAllInActiveCategories()
        //{
        //    DataTable dt = CategoriesManager.GetAllInActiveCategories();

        //    DataView dataView = dt.DefaultView;
        //    if (dt != null)
        //    {
        //        for (short i = 0; i < dataView.Count; i++)
        //        {
        //            Console.Write(dataView[i][0]);
        //            Console.Write(dataView[i][1]);
        //        }
        //    }
        //    else
        //        Console.WriteLine("Don't There Categories");
        //}

        //static void TestFindBookByID(long ID)
        //{
        //    BooksManager book = BooksManager.FindByID(ID);

        //    if (book != null)
        //    {
        //        //Console.WriteLine($"BookID    : {book.BookID}");
        //        Console.WriteLine($"Title     : {book.Title}");
        //        Console.WriteLine($"ISBN      : {book.ISBN}");
        //        Console.WriteLine($"Publisher : {book.Publisher}");
        //        Console.WriteLine($"BookImagePath : {book.BookImagePath}");
        //        Console.WriteLine($"CategoryID : {book.CategoryID}");
        //        Console.WriteLine($"AdditionalDetials : {book.AdditionalDetails}");
        //    }
        //    else
        //        Console.WriteLine("Not Found This Book ID " + ID);
        //}
        //static void TestFindBookByTitle(string Title)
        //{
        //    BooksManager book = BooksManager.FindByTitle(Title);

        //    if (book != null)
        //    {
        //        //Console.WriteLine($"BookID    : {book.BookID}");
        //        Console.WriteLine($"Title     : {book.Title}");
        //        Console.WriteLine($"ISBN      : {book.ISBN}");
        //        Console.WriteLine($"Publisher : {book.Publisher}");
        //        Console.WriteLine($"BookImagePath : {book.BookImagePath}");
        //        Console.WriteLine($"CategoryID : {book.CategoryID}");
        //        Console.WriteLine($"AdditionalDetials : {book.AdditionalDetails}");
        //    }
        //    else
        //        Console.WriteLine("Not Found This Book Title " + Title);
        //}

        //static void TestAddNewBook()
        //{
        //    BooksManager book = new BooksManager();
        //    book.Title = "Java";
        //    book.ISBN = "1598";
        //    DateTime dt = new DateTime(2022, 11, 01);
        //    book.Publisher = dt;
        //    book.CategoryID = 1;

        //    if (book.Save())
        //        Console.WriteLine("Added Successfully");
        //    else
        //        Console.WriteLine("Added Failed");
        //}

        //static void TestUpdateBook(long ID)
        //{
        //    BooksManager book = BooksManager.FindByID(ID);

        //    if (book != null)
        //    {
        //        book.Title = "C";

        //        if (book.Save())
        //            Console.WriteLine("Updated Successfully");
        //        else
        //            Console.WriteLine("Update Failed");
        //    }
        //    else
        //        Console.WriteLine($"The Book ID {ID} Is Not Found");
        //}

        //static void TestDeleteBook(long ID)
        //{
        //    if (BooksManager.IsExistsAndActiveBook(ID) && !BooksManager.IsExistsAndInActiveBook(ID))
        //    {
        //        if (BooksManager.Delete(ID))
        //            Console.WriteLine("Deleted Successfully");
        //        else
        //            Console.WriteLine("Deleted Failed");
        //    }

        //    else if (!BooksManager.IsExistsAndActiveBook(ID) && BooksManager.IsExistsAndInActiveBook(ID))
        //    {
        //        if (BooksManager.ActiveBook(ID))
        //            Console.WriteLine("Activating Successfully");
        //        else
        //            Console.WriteLine("Activating Failed");
        //    }

        //    else
        //        Console.WriteLine($"This Book ID {ID} Not Found");
        //}

        //static void TestExistsInActiveBooks(long ID)
        //{
        //    if (BooksManager.IsExistsAndInActiveBook(ID))
        //        Console.WriteLine("Is Founded");
        //    else
        //        Console.WriteLine("Not Founded");
        //}
        //static void TestExists_ActiveBooks(long ID)
        //{
        //    if (BooksManager.IsExistsAndActiveBook(ID))
        //        Console.WriteLine("Is Founded");
        //    else
        //        Console.WriteLine("Not Founded");
        //}


        //static void TestGetAllActiveBooks()
        //{
        //    DataTable ActiveBooks = BooksManager.GetAllActiveBooks();

        //    if (ActiveBooks.Rows.Count > 0)
        //    {
        //        DataView view = ActiveBooks.DefaultView;
        //        for (short i = 0; i < view.Count; i++)
        //        {
        //            Console.WriteLine($"BookID            : {view[i][0]}");
        //            Console.WriteLine($"Title             : {view[i][1]}");
        //            Console.WriteLine($"ISBN              : {view[i][2]}");
        //            Console.WriteLine($"Publisher         : {view[i][3]}");
        //            Console.WriteLine($"BookImagePath     : {view[i][4]}");
        //            Console.WriteLine($"CategoryID        : {view[i][5]}");
        //            Console.WriteLine($"AdditionalDetails : {view[i][6]}");
        //            Console.WriteLine($"BookStatus        : {view[i][7]}");
        //        }
        //    }
        //}

        //static void TestGetAllInActiveBooks()
        //{
        //    DataTable InActiveBooks = BooksManager.GetAllInActiveBooks();

        //    if (InActiveBooks.Rows.Count > 0)
        //    {
        //        DataView view = InActiveBooks.DefaultView;
        //        for (short i = 0; i < view.Count; i++)
        //        {
        //            Console.WriteLine($"BookID            : {view[i][0]}");
        //            Console.WriteLine($"Title             : {view[i][1]}");
        //            Console.WriteLine($"ISBN              : {view[i][2]}");
        //            Console.WriteLine($"Publisher         : {view[i][3]}");
        //            Console.WriteLine($"BookImagePath     : {view[i][4]}");
        //            Console.WriteLine($"CategoryID        : {view[i][5]}");
        //            Console.WriteLine($"AdditionalDetails : {view[i][6]}");
        //            Console.WriteLine($"BookStatus        : {view[i][7]}");
        //        }
        //    }
        //}

        //static void TestFindAuthorByID(long ID)
        //{
        //    AuthorsManager author = AuthorsManager.FindByID(ID);

        //    if (author != null)
        //    {
        //        Console.WriteLine($"AuthorName        : {author.AuthorName}");
        //        Console.WriteLine($"Phone             : {author.Phone}");
        //        Console.WriteLine($"Email             : {author.Email}");
        //        Console.WriteLine($"AuthorStatus      : {author.AuthorStatus}");
        //    }

        //    else
        //        Console.WriteLine($"This Author ID {ID} Is Not Found");
        //}
        //static void TestFindAuthorByName(string Name)
        //{
        //    AuthorsManager author = AuthorsManager.FindByName(Name);

        //    if (author != null)
        //    {
        //        Console.WriteLine($"AuthorName        : {author.AuthorName}");
        //        Console.WriteLine($"Phone             : {author.Phone}");
        //        Console.WriteLine($"Email             : {author.Email}");
        //        Console.WriteLine($"AuthorStatus      : {author.AuthorStatus}");
        //    }

        //    else
        //        Console.WriteLine($"This Author Name {Name} Is Not Found");
        //}

        //static void TestAddNewAuthor()
        //{
        //    AuthorsManager author = new AuthorsManager();
        //    author.AuthorName = "Ahmed";
        //    author.Phone = "774934117";
        //    //author.Email = "ahmed@gmail.com";

        //    if (author.Save())
        //        Console.WriteLine("Added Successfully");
        //    else
        //        Console.WriteLine("Added Failed");
        //}

        //static void TestUpdateAuthor(long ID)
        //{
        //    AuthorsManager author = AuthorsManager.FindByID(ID);

        //    if (author != null)
        //    {
        //        author.AuthorName = "Ali";
        //        author.Phone = "774934119";
        //        //author.Email = "ali@gmail.com";

        //        if (author.Save())
        //            Console.WriteLine("Updated Successfully");
        //        else
        //            Console.WriteLine("Update Failed");
        //    }

        //    else
        //        Console.WriteLine($"This Author ID {ID} Is Not Found");
        //}

        //static void TestIsExistsAndActiveAuthor(long ID)
        //{
        //    if (AuthorsManager.IsExistsAndActiveAuthor(ID))
        //        Console.WriteLine("Existing And Activating");
        //    else
        //        Console.WriteLine("Not Existing OR Activating");
        //}
        //static void TestIsExistsAndInActiveAuthor(long ID)
        //{
        //    if (AuthorsManager.IsExistsAndInActiveAuthor(ID))
        //        Console.WriteLine("Existing And InActivating");
        //    else
        //        Console.WriteLine("Not Existing OR InActivating");
        //}

        //static void TestDeleteAuthor(long ID)
        //{
        //    if (AuthorsManager.IsExistsAndActiveAuthor(ID) && !AuthorsManager.IsExistsAndInActiveAuthor(ID))
        //    {
        //        if (AuthorsManager.Delete(ID))
        //            Console.WriteLine("Deleted Successfully");
        //        else
        //            Console.WriteLine("Deleted Failed");
        //    }

        //    else if (!AuthorsManager.IsExistsAndActiveAuthor(ID) &&
        //             AuthorsManager.IsExistsAndInActiveAuthor(ID))
        //    {
        //        if (AuthorsManager.ActiveAuthor(ID))
        //            Console.WriteLine("Activating Successfully");
        //        else
        //            Console.WriteLine("Activating Failed");
        //    }

        //    else
        //        Console.WriteLine($"This Author ID {ID} Not Found");
        //}

        //static void TestGetAllActiveAuthors()
        //{
        //    DataView view = AuthorsManager.GetAllActiveAuthors().DefaultView;

        //    if (view.Count > 0)
        //    {
        //        for (short i = 0; i < view.Count; i++)
        //        {
        //            Console.WriteLine($"AuthorID          : {view[i][0]}");
        //            Console.WriteLine($"AuthorName        : {view[i][1]}");
        //            Console.WriteLine($"Phone             : {view[i][2]}");
        //            Console.WriteLine($"Email             : {view[i][3]}");
        //            Console.WriteLine($"AuthorStatus      : {view[i][4]}");
        //        }
        //    }

        //    else
        //        Console.WriteLine("Don't Any Author");
        //}
        //static void TestGetAllInActiveAuthors()
        //{
        //    DataView view = AuthorsManager.GetAllInActiveAuthors().DefaultView;

        //    if (view.Count > 0)
        //    {
        //        for (short i = 0; i < view.Count; i++)
        //        {
        //            Console.WriteLine($"AuthorID          : {view[i][0]}");
        //            Console.WriteLine($"AuthorName        : {view[i][1]}");
        //            Console.WriteLine($"Phone             : {view[i][2]}");
        //            Console.WriteLine($"Email             : {view[i][3]}");
        //            Console.WriteLine($"AuthorStatus      : {view[i][4]}");
        //        }
        //    }

        //    else
        //        Console.WriteLine("Don't Any Author");
        //}

        //static void TestBook_Author_FindByName(string Name)
        //{
        //    Books_Authors_Manager book_Author = Books_Authors_Manager.FindByName(Name);

        //    if (book_Author != null)
        //    {
        //        Console.WriteLine($"AuthorName : {book_Author.AuthorName}");
        //        Console.WriteLine($"BookName   : {book_Author.BookName}");
        //    }

        //    else
        //        Console.WriteLine("Don't Book And Author");
        //}

        //static void TestGetAllBooks_Authors()
        //{
        //    DataView view = Books_Authors_Manager.GetAllBooks_Authors().DefaultView;

        //    if (view.Count > 0)
        //    {
        //        for (short i = 0; i < view.Count; i++)
        //        {
        //            Console.WriteLine($"ID : {view[i][0]}");
        //            Console.WriteLine($"AuthorName : {view[i][1]}");
        //            Console.WriteLine($"BookName : {view[i][2]}");
        //            Console.WriteLine($"Status : {view[i][3]}\n");
        //        }
        //    }

        //    else
        //        Console.WriteLine("Not Found Any Book And Author");
        //}

        //static void TestAddNewBook_Author()
        //{
        //    Books_Authors_Manager book_author = new Books_Authors_Manager();
        //    book_author.AuthorName = "Ali";
        //    book_author.BookName = "C";

        //    if (book_author.Save())
        //        Console.WriteLine("Added Successfully");
        //    else
        //        Console.WriteLine("Added Failed");
        //}

        //static void TestBookCopiesFindByName(string Name)
        //{
        //    BookCopiesManager copy = BookCopiesManager.FindByName(Name);

        //    if (copy != null)
        //    {
        //        Console.WriteLine($"BookCopyID     : {copy.BookCopyID}");
        //        Console.WriteLine($"BookName       : {copy.BookID}");
        //        Console.WriteLine($"BookCopyStatus : {copy.BookCopyStatus}");
        //        Console.WriteLine($"RecordStatus   : {copy.RecordStatus}");
        //    }
        //    else
        //        Console.WriteLine("Not Found Book Copy");
        //}
        //static void TestBookCopiesFindByID(long ID)
        //{
        //    BookCopiesManager copy = BookCopiesManager.FindByID(ID);

        //    if (copy != null)
        //    {
        //        Console.WriteLine($"BookCopyID     : {copy.BookCopyID}");
        //        Console.WriteLine($"BookName       : {copy.BookID}");
        //        Console.WriteLine($"BookCopyStatus : {copy.BookCopyStatus}");
        //        Console.WriteLine($"RecordStatus   : {copy.RecordStatus}");
        //    }
        //    else
        //        Console.WriteLine("Not Found Book Copy");
        //}

        //static void TestAddNewBookCopy()
        //{
        //    BookCopiesManager book_copy = new BookCopiesManager();
        //    book_copy.BookID = "C++";

        //    if (book_copy.Save())
        //        Console.WriteLine("Added Successfully");
        //    else
        //        Console.WriteLine("Added Failed");
        //}
        //static void TestUpdateBookCopy(long ID)
        //{
        //    BookCopiesManager book_copy = BookCopiesManager.FindByID(ID);

        //    if (book_copy != null)
        //    {
        //        book_copy.BookCopyStatus = false;

        //        if (book_copy.Save())
        //            Console.WriteLine("Updated Successfully");
        //        else
        //            Console.WriteLine("Updated Failed");
        //    }
        //}

        //static void TestDeleteBookCopy(long ID)
        //{
        //    if (BookCopiesManager.IsExistsBy(ID))
        //    {
        //        if (BookCopiesManager.Delete(ID))
        //            Console.WriteLine("Deleted Successfully");
        //        else
        //            Console.WriteLine("Deleted Failed");
        //    }
        //    else
        //        Console.WriteLine("The Book Copy Is Not Exists");
        //}

        //static void TestActiveBookCopy(long ID)
        //{
        //    if (BookCopiesManager.IsExistsBy(ID))
        //    {
        //        if (BookCopiesManager.ActiveBookCopy(ID))
        //            Console.WriteLine("Activating Successfully");
        //        else
        //            Console.WriteLine("Activating Failed");
        //    }
        //    else
        //        Console.WriteLine("The Book Copy Is Not Exists");
        //}

        //static void TestGetAllActiveBookCopies()
        //{
        //    DataView view = BookCopiesManager.GetAllActiveBookCopies().DefaultView;

        //    if (view.Count > 0)
        //    {
        //        for (short i = 0; i < view.Count; i++)
        //        {
        //            Console.WriteLine($"BookCopyID     : {view[i][0]}");
        //            Console.WriteLine($"BookName       : {view[i][1]}");
        //            Console.WriteLine($"BookCopyStatus : {view[i][2]}");
        //            Console.WriteLine($"RecordStatus   : {view[i][3]}");
        //        }
        //    }
        //}

        //static void TestGetAllInActiveBookCopies()
        //{
        //    DataView view = BookCopiesManager.GetAllInActiveBookCopies().DefaultView;

        //    if (view.Count > 0)
        //    {
        //        for (short i = 0; i < view.Count; i++)
        //        {
        //            Console.WriteLine($"BookCopyID     : {view[i][0]}");
        //            Console.WriteLine($"BookName       : {view[i][1]}");
        //            Console.WriteLine($"BookCopyStatus : {view[i][2]}");
        //            Console.WriteLine($"RecordStatus   : {view[i][3]}");
        //        }
        //    }
        //}

        //static void TestUserFindByID(long ID)
        //{
        //    UsersManager user = UsersManager.FindByID(ID);

        //    if (user != null)
        //    {
        //        Console.WriteLine($"UserID     : {user.UserID}");
        //        Console.WriteLine($"UserName   : {user.UserName}");
        //        Console.WriteLine($"Phone      : {user.Phone}");
        //        Console.WriteLine($"Email      : {user.Email}");
        //        Console.WriteLine($"UserStatus : {user.UserStatus}");
        //    }
        //    else
        //        Console.WriteLine("User Not Found");
        //}
        //static void TestUserFindByName(string UserName)
        //{
        //    UsersManager user = UsersManager.FindByName(UserName);

        //    if (user != null)
        //    {
        //        Console.WriteLine($"UserID     : {user.UserID}");
        //        Console.WriteLine($"UserName   : {user.UserName}");
        //        Console.WriteLine($"Phone      : {user.Phone}");
        //        Console.WriteLine($"Email      : {user.Email}");
        //        Console.WriteLine($"UserStatus : {user.UserStatus}");
        //    }
        //    else
        //        Console.WriteLine("User Not Found");
        //}

        //static void TestAddNewUser()
        //{
        //    UsersManager user = new UsersManager();

        //    user.UserName = "Maher";
        //    user.Phone = "774934115";
        //    user.Email = "ali3@gmail.com";

        //    if (user.Save())
        //        Console.WriteLine("Added Successfully");
        //    else
        //        Console.WriteLine("Added Failed");
        //}
        //static void TestUpdateUser(long ID)
        //{
        //    UsersManager user = UsersManager.FindByID(ID);

        //    if (user != null)
        //    {                
        //        user.Phone = "774934115";
        //        user.Email = "maher@gmail.com";
                
        //        if (user.Save())
        //            Console.WriteLine("Updated Successfully");
        //        else
        //            Console.WriteLine("Updated Failed");
        //    }

        //    else
        //        Console.WriteLine($"This User ID {ID} Not Found");
        //}

        //static void TestDeleteUser(long ID)
        //{
        //    if(UsersManager.IsExists(ID))
        //    {
        //        if (UsersManager.Delete(ID))
        //            Console.WriteLine("Deleted Successfully");
        //        else
        //            Console.WriteLine("Deleted Failed");
        //    }
        //    else
        //        Console.WriteLine($"This User ID {ID} Not Exists");
        //}

        //static void TestGetAllActiveUsers()
        //{
        //    DataView view = UsersManager.GetAllActiveUsers().DefaultView;

        //    if (view.Count > 0)
        //    {
        //        for (short i = 0; i < view.Count; i++)
        //        {
        //            Console.WriteLine($"UserID     : {view[i][0]}");
        //            Console.WriteLine($"UserName   : {view[i][1]}");
        //            Console.WriteLine($"Phone      : {view[i][2]}");
        //            Console.WriteLine($"Eamil      : {view[i][3]}");
        //            Console.WriteLine($"UserStatus : {view[i][4]}");
        //        }
        //    }
        //}
        //static void TestGetAllInActiveUsers()
        //{
        //    DataView view = UsersManager.GetAllInActiveUsers().DefaultView;

        //    if (view.Count > 0)
        //    {
        //        for (short i = 0; i < view.Count; i++)
        //        {
        //            Console.WriteLine($"UserID     : {view[i][0]}");
        //            Console.WriteLine($"UserName   : {view[i][1]}");
        //            Console.WriteLine($"Phone      : {view[i][2]}");
        //            Console.WriteLine($"Eamil      : {view[i][3]}");
        //            Console.WriteLine($"UserStatus : {view[i][4]}");
        //        }
        //    }
        //}

        //static void TestActiveUser(long ID)
        //{
        //    if (UsersManager.ActiveUser(ID))
        //        Console.WriteLine("Activating Successfully");
        //    else
        //        Console.WriteLine("Activating Failed");
        //}

        //static void TestReservationFindByID(long ID)
        //{
        //    ReservationsManager reservation = ReservationsManager.FindByID(ID);

        //    if (reservation != null)
        //    {
        //        Console.WriteLine($"ReservationID     : {reservation.PK_ReservationID}");
        //        Console.WriteLine($"UserName          : {reservation.FK_UserID}");
        //        Console.WriteLine($"BookCopyID        : {reservation.FK_BookCopyID}");
        //        Console.WriteLine($"ReservationDate   : {reservation.ReservationDate}");
        //        Console.WriteLine($"ReservationStatus : {reservation.ReservationStatus}");
        //        Console.WriteLine($"RecordStatus      : {reservation.RecordStatus}");
        //    }
        //    else
        //        Console.WriteLine($"This Reservation ID {ID} Is Not Found");
        //}

        //static void TestAddNewReservation()
        //{
        //    string UserName = "Mohammed Ahmed";

        //    ReservationsManager reservation = new ReservationsManager();

        //    reservation.FK_UserID = UsersManager.GetUserIDByUserName(UserName);
        //    reservation.FK_BookCopyID = 4;

        //    if (reservation.Save())
        //        Console.WriteLine("Added Successfully");
        //    else
        //        Console.WriteLine("Added Failed");
        //}

        //static void TestUpdateReservation(long ID)
        //{
        //    ReservationsManager reservation = ReservationsManager.FindByID(ID);

        //    if(reservation != null)
        //    {
        //        reservation.ReservationStatus = false;

        //        if (reservation.Save())
        //            Console.WriteLine("Updated Successfully:-)");
        //        else
        //            Console.WriteLine("Update Failed");
        //    }
        //}

        //static void TestExistsReservation(long ID)
        //{
        //    if (ReservationsManager.IsExists(ID))
        //        Console.WriteLine("Existsting");
        //    else
        //        Console.WriteLine($"This Reservation ID {ID} Not Existsting");
        //}

        //static void TestDeleteReservation(long ID)
        //{
        //    if (ReservationsManager.IsExists(ID))
        //    {
        //        if (ReservationsManager.Delete(ID))
        //            Console.WriteLine("Deleted Successfully");
        //        else
        //            Console.WriteLine("Deleted Failed");
        //    }
        //    else
        //        Console.WriteLine($"This Reservation ID {ID} Not Existing");
        //}

        //static void TestReturnInActiveRecordReservation(long ID)
        //{
        //    if (ReservationsManager.IsExists(ID))
        //    {
        //        if (ReservationsManager.ActiveReservation(ID))
        //            Console.WriteLine("Activating Successfully");
        //        else
        //            Console.WriteLine("Activating Failed");
        //    }
        //    else
        //        Console.WriteLine($"This Reservation ID {ID} Not Existing");
        //}

        //static void TestGetAllReservations()
        //{
        //    DataView view = ReservationsManager.GetAllReservations().DefaultView;

        //    if (view.Count > 0)
        //    {

        //        Console.WriteLine("All Reservations Activating:\n");
        //        for (short i = 0; i < view.Count; i++)
        //        {
        //            Console.WriteLine($"ReservationID : {view[i][0]}");
        //            Console.WriteLine($"UserName : {view[i][1]}");
        //            Console.WriteLine($"BookCopyID : {view[i][2]}");
        //            Console.WriteLine($"BookName : {view[i][3]}");
        //            Console.WriteLine($"ReservationDate : {view[i][4]}");
        //            Console.WriteLine($"ReservationStatus : {view[i][5]}");
        //            Console.WriteLine($"RecordStatus : {view[i][6]}");
        //            Console.WriteLine("---------------------------------------------------------");
        //        }
        //    }

        //    else
        //        Console.WriteLine("Don't There Any Record Reservation");
        //}
        //static void TestGetAllInActiveReservations()
        //{
        //    DataView view = ReservationsManager.GetAllInActiveReservations().DefaultView;

        //    if (view.Count > 0)
        //    {
        //        Console.WriteLine("All Reservations In Activating:\n");
        //        for (short i = 0; i < view.Count; i++)
        //        {
        //            Console.WriteLine($"ReservationID : {view[i][0]}");
        //            Console.WriteLine($"UserName : {view[i][1]}");
        //            Console.WriteLine($"BookCopyID : {view[i][2]}");
        //            Console.WriteLine($"BookName : {view[i][3]}");
        //            Console.WriteLine($"ReservationDate : {view[i][4]}");
        //            Console.WriteLine($"ReservationStatus : {view[i][5]}");
        //            Console.WriteLine($"RecordStatus : {view[i][6]}");
        //            Console.WriteLine("---------------------------------------------------------");
        //        }
        //    }

        //    else
        //        Console.WriteLine("Don't There Any Record Reservation");
        //}


        //static void TestBorrowFindByID(long ID)
        //{
        //    BorrowingManager borrow = BorrowingManager.FindByID(ID);

        //    if(borrow != null)
        //    {
        //        Console.WriteLine($"BorrowID         : {borrow.BorrowID}");
        //        Console.WriteLine($"BookCopyID       : {borrow.BookCopyID}");
        //        Console.WriteLine($"UserID           : {borrow.UserID}");
        //        Console.WriteLine($"BorrowingDate    : {borrow.BorrowingDate}");
        //        Console.WriteLine($"DueDate          : {borrow.DueDate}");
        //        Console.WriteLine($"ActualReturnDate : {borrow.ActualReturnDate}");
        //        Console.WriteLine($"BorrowStatus     : {borrow.BorrowStatus}");
        //    }

        //    else
        //        Console.WriteLine($"This Borrow {ID} Not Found");
        //}

        //static void TestAddNewBorrow()
        //{
        //    BorrowingManager borrow = new BorrowingManager();

        //    borrow.BookCopyID = 1;
        //    borrow.UserID = 3;
        //    borrow.BorrowingDate = DateTime.Now;

        //    if (borrow.Save())
        //        Console.WriteLine("Added Successfully");
        //    else
        //        Console.WriteLine("Added Failed");
        //}

        //static void TestUpdateBorrow(long ID)
        //{
        //    BorrowingManager borrow = BorrowingManager.FindByID(ID);

        //    if( borrow != null )
        //    {
        //        //borrow.ActualReturnDate = new DateTime(2025, 10, 11);
        //        borrow.BorrowStatus = false; 

        //        if (borrow.Save())
        //            Console.WriteLine("Updated Successfully");
        //        else
        //            Console.WriteLine("Updated Failed");
        //    }
        //}

        //static void TestDeleteBorrow(long ID)
        //{
        //    if(BorrowingManager.IsExists(ID))
        //    {
        //        if (BorrowingManager.Delete(ID))
        //            Console.WriteLine("Deleted Successfully");
        //        else
        //            Console.WriteLine("Deleted Failed");
        //    }
        //    else
        //        Console.WriteLine($"{ID} Not Existing");
        //}
        //static void TestActiveBorrow(long ID)
        //{
        //    if (BorrowingManager.IsExists(ID))
        //    {
        //        if (BorrowingManager.ActiveBorrow(ID))
        //            Console.WriteLine("Activating Successfully");
        //        else
        //            Console.WriteLine("Activating Failed");
        //    }
        //    else
        //        Console.WriteLine($"{ID} Not Existing");
        //}

        //static void TestGetAllBorrowing()
        //{
        //    DataView view = BorrowingManager.GetAllBorrowing().DefaultView;

        //    if(view.Count > 0)
        //    {
        //        for(short i = 0; i < view.Count; i++)
        //        {
        //            Console.WriteLine($"BorrowID : {view[i][0]}");
        //            Console.WriteLine($"UserName : {view[i][1]}");
        //            Console.WriteLine($"BookCopyID : {view[i][2]}");
        //            Console.WriteLine($"BookName : {view[i][3]}");
        //            Console.WriteLine($"BorrowDate : {view[i][4]}");
        //            Console.WriteLine($"DueDate : {view[i][5]}");
        //            Console.WriteLine($"ActualReturnDate : {view[i][6]}");
        //            Console.WriteLine($"BorrowStatus : {view[i][7]}");
        //        }
        //    }
        //    else
        //        Console.WriteLine("Doesn't Any Borrow Active");
        //}

        //static void TestGetAllInActiveBorrowing()
        //{
        //    DataView view = BorrowingManager.GetAllInActiveBorrowing().DefaultView;

        //    if (view.Count > 0)
        //    {
        //        for (short i = 0; i < view.Count; i++)
        //        {
        //            Console.WriteLine($"BorrowID : {view[i][0]}");
        //            Console.WriteLine($"UserName : {view[i][1]}");
        //            Console.WriteLine($"BookCopyID : {view[i][2]}");
        //            Console.WriteLine($"BookName : {view[i][3]}");
        //            Console.WriteLine($"BorrowDate : {view[i][4]}");
        //            Console.WriteLine($"DueDate : {view[i][5]}");
        //            Console.WriteLine($"ActualReturnDate : {view[i][6]}");
        //            Console.WriteLine($"BorrowStatus : {view[i][7]}");
        //        }
        //    }
        //    else
        //        Console.WriteLine("Doesn't Any Borrow InActive");
        //}

        //static void TestFineFindByID(long ID)
        //{
        //    FinesManager fine = FinesManager.FindByID(ID);

        //    if (fine != null)
        //    {
        //        Console.WriteLine($"FineID : {fine.FineID}");
        //        Console.WriteLine($"UserID : {fine.UserID}");
        //        Console.WriteLine($"BorrowID : {fine.BorrowID}");
        //        Console.WriteLine($"FineAmount : {fine.FineAmount}");
        //        Console.WriteLine($"FineStatus : {fine.FineStatus}");
        //    }
        //    else
        //        Console.WriteLine($"This {ID} Not Found");
        //}

        //static void TestAddNewFine()
        //{
        //    FinesManager fine = new FinesManager();

        //    string UserName = "Mohammed Ahmed";
        //    fine.UserID = UsersManager.GetUserIDByUserName(UserName);
        //    fine.BorrowID = BorrowingManager.GetBorrowIDForUser(fine.UserID);
        //    fine.FineAmount = 100;

        //    if (fine.Save())
        //        Console.WriteLine("Added Successfully");
        //    else
        //        Console.WriteLine("Added Failed");
        //}

        //static void TestUpdateFine(long ID)
        //{
        //    FinesManager fine = FinesManager.FindByID(ID);

        //    if (fine != null)
        //    {
        //        fine.FineAmount = 200;

        //        if (fine.Save())
        //            Console.WriteLine("Updated Successfully");
        //        else
        //            Console.WriteLine("Update Failed");
        //    }

        //    else
        //        Console.WriteLine($"This {ID} Not Found");
        //}

        //static void TestDeleteFine(long ID)
        //{
        //    if (FinesManager.IsExists(ID))
        //    {
        //        if (FinesManager.Delete(ID))
        //            Console.WriteLine("Deleted Successfully");
        //        else
        //            Console.WriteLine("Deleted Failed");
        //    }
        //    else
        //        Console.WriteLine($"This Fine {ID} Is Not Exists");
        //}

        //static void TestActiveFine(long ID)
        //{
        //    if(FinesManager.IsExists(ID))
        //    {
        //        if (FinesManager.ActiveFine(ID))
        //            Console.WriteLine("Activating Successfully");
        //        else
        //            Console.WriteLine("Activating Failed");
        //    }
        //    else
        //        Console.WriteLine($"This {ID} Is Not Existing");
        //}

        //static void TestGetAllFines()
        //{
        //    DataView view = FinesManager.GetAllFines().DefaultView;

        //    if (view.Count > 0)
        //    {
        //        Console.WriteLine("Fines Active");
        //        for (short i = 0; i < view.Count; i++)
        //        {
        //            Console.WriteLine($"FineID : {view[i][0]}");
        //            Console.WriteLine($"UserName : {view[i][1]}");
        //            Console.WriteLine($"BorrowID : {view[i][2]}");
        //            Console.WriteLine($"BookCopyID : {view[i][3]}");
        //            Console.WriteLine($"Title : {view[i][4]}");
        //            Console.WriteLine($"FineAmount : {view[i][5]}");
        //            Console.WriteLine($"FineStatus : {view[i][6]}\n");
        //        }
        //    }
        //    else
        //        Console.WriteLine("Doesn't Any Fine Active");
        //}
        //static void TestGetAllInActiveFines()
        //{
        //    DataView view = FinesManager.GetAllInActiveFines().DefaultView;

        //    if (view.Count > 0)
        //    {
        //        Console.WriteLine("Fines InActive");
        //        for (short i = 0; i < view.Count; i++)
        //        {
        //            Console.WriteLine($"FineID : {view[i][0]}");
        //            Console.WriteLine($"UserName : {view[i][1]}");
        //            Console.WriteLine($"BorrowID : {view[i][2]}");
        //            Console.WriteLine($"BookCopyID : {view[i][3]}");
        //            Console.WriteLine($"Title : {view[i][4]}");
        //            Console.WriteLine($"FineAmount : {view[i][5]}");
        //            Console.WriteLine($"FineStatus : {view[i][6]}\n");
        //        }
        //    }
        //    else
        //        Console.WriteLine("Doesn't Any Fine InActive");
        //}

        static void Main(string[] args)
        {
            //TestSettings(2);
            //TestUpdateSetting(2);

            //TestFindCategoryByID(1);
            //TestFindCategoryByName("Programming");

            //TestAddNewCategory();

            //TestCategoryIsExists(10);

            //TestDeleteCategory(1);

            //Console.WriteLine("Get All Active Categories");
            //TestGetAllActiveCategories();

            //Console.WriteLine("\nGet All In Active Categories");
            //TestGetAllInActiveCategories();

            //TestFindBookByID(1);
            //TestFindBookByTitle("C++");

            //TestAddNewBook();

            //TestUpdateBook(3);

            //TestDeleteBook(3);

            //TestGetAllActiveBooks();
            //TestGetAllInActiveBooks();

            //TestExistsInActiveBooks(1);
            //TestExists_ActiveBooks(3);

            //TestFindAuthorByID(1);
            //TestFindAuthorByName("Mohammed Alhazmi");

            //TestAddNewAuthor();
            //TestUpdateAuthor(4);

            //TestIsExistsAndActiveAuthor(30);
            //TestIsExistsAndInActiveAuthor(3);

            //TestDeleteAuthor(1);
            //TestDeleteAuthor(3);
            //TestDeleteAuthor(4);
            //TestDeleteAuthor(6);

            //TestGetAllActiveAuthors();
            //TestGetAllInActiveAuthors();

            //TestBook_Author_FindByName("Ahmed");
            //TestGetAllBooks_Authors();

            //TestAddNewBook_Author();


            //TestBookCopiesFindByName("C++");
            //Console.WriteLine();
            //TestBookCopiesFindByID(3);

            //TestAddNewBookCopy();
            //TestUpdateBookCopy(1);

            //TestDeleteBookCopy(1);
            //TestDeleteBookCopy(2);
            //TestActiveBookCopy(1);

            //TestGetAllActiveBookCopies();
            //Console.WriteLine("\n");
            //TestGetAllInActiveBookCopies();

            //TestUserFindByID(1);
            //Console.WriteLine();
            //TestUserFindByName("Mohammed Ahmed");


            //TestAddNewUser();
            //TestUpdateUser(4);

            //TestDeleteUser(4);
            //TestDeleteUser(3);

            //TestGetAllActiveUsers();
            //Console.WriteLine();
            //TestGetAllInActiveUsers();

            //TestActiveUser(3);
            //TestActiveUser(4);

            //TestReservationFindByID(1);

            //TestAddNewReservation();

            //TestUpdateReservation(1);

            //TestExistsReservation(10);

            //TestDeleteReservation(1);
            //TestDeleteReservation(2);
            //TestDeleteReservation(3);
            //TestDeleteReservation(4);

            //TestReturnInActiveRecordReservation(1);

            //TestGetAllReservations();
            //TestGetAllInActiveReservations();

            //TestBorrowFindByID(6);

            //TestAddNewBorrow();

            //TestUpdateBorrow(6);

            //TestDeleteBorrow(60);
            //TestActiveBorrow(70);

            //TestGetAllBorrowing();
            //Console.WriteLine();
            //TestGetAllInActiveBorrowing();

            //TestFineFindByID(2);

            //TestAddNewFine();
            //TestUpdateFine(7);

            //TestDeleteFine(2);
            //TestDeleteFine(3);
            //TestDeleteFine(4);

            //TestActiveFine(7);


            //TestGetAllFines();
            //Console.WriteLine();
            //TestGetAllInActiveFines();

            Console.ReadKey();  
        }
    }
}