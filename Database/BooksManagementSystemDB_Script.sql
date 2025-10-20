
--CREATE DATABASE BooksManagementSystemDB
--USE BooksManagementSystemDB


-- Settings
CREATE TABLE Settings
(
	SettingID SMALLINT NOT NULL IDENTITY(1,1),
	DefaultDaysToBorrow SMALLINT NOT NULL,
	DefaultPricePreDay DECIMAL NOT NULL,

	CONSTRAINT PK_SettingID PRIMARY KEY CLUSTERED(SettingID)
);

ALTER TABLE Settings 
ADD CONSTRAINT DF_DefaultDaysToBorrow DEFAULT 3 FOR DefaultDaysToBorrow;

ALTER TABLE Settings
ADD CONSTRAINT DF_DefaultPricePreDay DEFAULT 100 FOR DefaultPricePreDay;
--------------------------------------------------------------------------------

-- Categories
CREATE TABLE Categories
(
	CategoryID INT NOT NULL IDENTITY(1,1),
	CategoryName NVARCHAR(200) NOT NULL,
	CategoryStatus BIT NOT NULL,

	CONSTRAINT PK_CategoryID PRIMARY KEY CLUSTERED(CategoryID),
	CONSTRAINT UQ_CategoryName UNIQUE(CategoryName)
);
ALTER TABLE Categories
ADD CONSTRAINT DF_CategoryStatus DEFAULT 1 FOR CategoryStatus;

--ALTER TABLE Categories
--ADD CONSTRAINT UQ_CategoryName UNIQUE(CategoryName)
----------------------------------------------------------------------------------

-- Books
CREATE TABLE Books
(
	BookID BIGINT NOT NULL IDENTITY(1,1),
	Title NVARCHAR(200) NOT NULL,
	ISBN NVARCHAR(200) NOT NULL,
	Publisher DATE NOT NULL,
	BookImagePath NVARCHAR(MAX),
	CategoryID INT NOT NULL,
	AdditionalDetials NVARCHAR(MAX),
	BookStatus BIT NOT NULL,

	CONSTRAINT PK_BookID PRIMARY KEY CLUSTERED(BookID),
	CONSTRAINT UQ_ISBN UNIQUE(ISBN),
	CONSTRAINT UQ_Title_CategoryID UNIQUE(Title,CategoryID),
	CONSTRAINT FK_CategoryID FOREIGN KEY(CategoryID) REFERENCES Categories(CategoryID)
);
ALTER TABLE Books
ADD CONSTRAINT DF_Publisher DEFAULT CAST(GETDATE() AS DATE) FOR Publisher;

ALTER TABLE Books
ADD CONSTRAINT DF_BookStatus DEFAULT 1 FOR BookStatus;
------------------------------------------------------------------------------------

-- Author
CREATE TABLE Authors
(
	AuthorID BIGINT NOT NULL IDENTITY(1,1),
	AuthorName NVARCHAR(200) NOT NULL,
	Phone NVARCHAR(9) NOT NULL,
	Email NVARCHAR(200),
	AuthorStatus BIT NOT NULL,

	CONSTRAINT PK_AuthoID PRIMARY KEY CLUSTERED(AuthorID),
	CONSTRAINT UQ_Author_Phone UNIQUE(Phone),
	--CONSTRAINT UQ_Author_Email UNIQUE(Email)
);

ALTER TABLE Authors
ADD CONSTRAINT DF_AuthorStatus DEFAULT 1 FOR AuthorStatus;

-- „·«ÕŸ… „Â„… Ãœ« 
-- «·«‰ ‰Õ‰ ‰—Ìœ ‰Ã⁄· Õﬁ· —ﬁ„ «·Â« › Ìﬁ»· «·ﬁÌ„… «·›«—€… Ê·ﬂ‰ —ﬁ„ «·Â« › ÌﬂÊ‰ ›—Ìœ
-- ·‰ Ì·»Ì —€» ‰« ·«‰Â Ìﬁ»· ’› Ê«Õœ ÌﬂÊ‰ ﬁÌ„… ›«—€… ÊÂ‰« „‘ﬂ·… UNIQUE ›»«” Œœ«„ ﬁÌœ «· ›—Ìœ «· ﬁ·ÌœÌ 
--filterd Index ›«·Õ· ·Â–Â «·„‘ﬂ·… ‰ﬁÊ„ »«‰‘«¡ ﬁÌœ «·›Â—” «·„’›Ï 
-- Â–« ÌﬁÊ„ »«‰‘«¡ ›Â—” ⁄·Ï «·Õﬁ· Ê«Ì÷« ÌÃ⁄· ﬁÌ„ «·”Ã·«  ›—Ìœ… ÊÌﬁ»· «Ì ⁄œœ „‰ «·’›Ê›  Õ ÊÌ ⁄·Ï ﬁÌ„… ›«—€…
-- ›ÂÊ ”—Ì⁄ ›Ì «·»ÕÀ Ê„ﬁ«—‰… «·ﬁÌ„… «·„—«œ «œŒ«·Â« „⁄ «·”Ã·«  ›ﬁÿ «·Ì  Õ ÊÌ ⁄·Ï ﬁÌ„… ·«‰ ·œÌÂ ›Â—” 
-- B-Tree ⁄„·Ì… «·»ÕÀ ”—Ì⁄… Ãœ« ÌﬁÊ„ »«⁄«œ…  — Ì» «·»Ì«‰«  Õ”» «·⁄„Êœ «·„›Â—” »«” Œœ«„ «·ÂﬂÌ· «·‘Ã—Ì 

CREATE UNIQUE  NONCLUSTERED INDEX UQX_Authors_Phone_NotNull
ON Authors(Phone)
WHERE Phone IS NOT NULL;

CREATE UNIQUE NONCLUSTERED INDEX UQX_Authors_Email_NotNull
ON Authors(Email)
WHERE Email IS NOT NULL;
----------------------------------------------------------------------------------

-- Books_Authors
CREATE TABLE Books_Authors
(
  BAID BIGINT NOT NULL IDENTITY(1,1),
  AuthorID BIGINT NOT NULL,
  BookID BIGINT NOT NULL,
  Book_Author_Status BIT NOT NULL,

  CONSTRAINT PK_BAID PRIMARY KEY CLUSTERED(BAID),
  CONSTRAINT FK_AuthorID FOREIGN KEY(AuthorID) REFERENCES Authors(AuthorID),
  CONSTRAINT FK_BA_BookID FOREIGN KEY(BookID) REFERENCES Books(BookID),
  -- ÷„«‰ «‰ ﬂ· „ƒ·› Ì— »ÿ »ﬂ «» „—… Ê«Õœ… ›ﬁÿ
  CONSTRAINT UQ_AuthorID_BookID UNIQUE(AuthorID,BookID)
);

ALTER TABLE Books_Authors
ADD CONSTRAINT DF_Book_Author_Status DEFAULT 1 FOR Book_Author_Status;
----------------------------------------------------------------------------------

-- Book Copies
CREATE TABLE BookCopies
(
  BookCopyID BIGINT NOT NULL IDENTITY(1,1),
  BookID BIGINT NOT NULL,
  CopyStatus BIT NOT NULL,
  RecordStatus BIT NOT NULL,

  CONSTRAINT PK_BookCopyID PRIMARY KEY CLUSTERED(BookCopyID),
  CONSTRAINT FK_From_BookCopies_BookID FOREIGN KEY(BookID) REFERENCES Books(BookID)
);
ALTER TABLE BookCopies
ADD CONSTRAINT DF_CopyStatus DEFAULT 0 FOR CopyStatus;

ALTER TABLE BookCopies
ADD CONSTRAINT DF_BookCopyRecordStatus DEFAULT 1 FOR RecordStatus;
-------------------------------------------------------------------

-- Users
CREATE TABLE Users
(
  UserID BIGINT NOT NULL IDENTITY(1,1),
  UserName NVARCHAR(200) NOT NULL,
  Phone NVARCHAR(9),
  Email NVARCHAR(200),
  UserStatus BIT NOT NULL,

  CONSTRAINT PK_UserID PRIMARY KEY CLUSTERED(UserID),
);

ALTER TABLE Users
ADD CONSTRAINT DF_UserStatus DEFAULT 1 FOR UserStatus;

CREATE UNIQUE NONCLUSTERED INDEX UQX_Users_Phone_NotNull
ON Users(Phone)
WHERE Phone IS NOT NULL;

CREATE UNIQUE NONCLUSTERED INDEX UQX_Authors_Email_NotNull
ON Users(Email)
WHERE Email IS NOT NULL;
-------------------------------------------------------------------

-- Reservations

CREATE TABLE Reservations
(
	ReservationID BIGINT NOT NULL IDENTITY(1,1),
	UserID BIGINT NOT NULL,
	BookCopyID BIGINT NOT NULL,
	ReservationDate DATE NOT NULL,
	ReservationStatus BIT NOT NULL,
	RecordStatus BIT NOT NULL,
	
	CONSTRAINT PK_ReservationID PRIMARY KEY CLUSTERED(ReservationID),
	CONSTRAINT FK_Reservations_UserID FOREIGN KEY(UserID) REFERENCES Users(UserID),
	CONSTRAINT FK_Reservations_BookCopyID FOREIGN KEY(BookCopyID) REFERENCES BookCopies(BookCopyID),
);

CREATE UNIQUE NONCLUSTERED INDEX UQX_UserID_BookCopyID_ReservationStatus
ON Reservations(UserID, BookCopyID, ReservationStatus)
WHERE (UserID IS NOT NULL) AND (BookCopyID IS NOT NULL) AND (ReservationStatus = 0);

ALTER TABLE Reservations
ADD CONSTRAINT DF_ReservationDate DEFAULT CAST(GETDATE() AS DATE) FOR ReservationDate;

ALTER TABLE Reservations
ADD CONSTRAINT DF_ReservationStatus DEFAULT 0 FOR ReservationStatus;

ALTER TABLE Reservations
ADD CONSTRAINT DF_ReservationRecordStatus DEFAULT 1 FOR RecordStatus;
-----------------------------------------------------------------------------------

-- Borrowing
CREATE TABLE Borrowing
(
	BorrowID BIGINT NOT NULL IDENTITY(1,1),
	BookCopyID BIGINT NOT NULL,
	UserID BIGINT NOT NULL,
	BorrowingDate DATE NOT NULL,
	DueDate DATE NOT NULL,
	ActualReturnDate DATE NULL,
	BorrowStatus BIT NOT NULL,

	CONSTRAINT PK_BorrowID PRIMARY KEY CLUSTERED(BorrowID),
	CONSTRAINT FK_Borrowing_BookCopyID FOREIGN KEY(BookCopyID) REFERENCES BookCopies(BookCopyID),
	CONSTRAINT FK_Borrowing_UserID FOREIGN KEY(UserID) REFERENCES Users(UserID)
);

ALTER TABLE Borrowing
ADD CONSTRAINT DF_BorrowingDate DEFAULT CAST(GETDATE() AS DATE) FOR BorrowingDate;

ALTER TABLE Borrowing
ADD CONSTRAINT DF_BorrowStatus DEFAULT 1 FOR BorrowStatus;

CREATE UNIQUE NONCLUSTERED INDEX UQX_BookCopyID_UesrID_BorrowStatus
ON Borrowing(BookCopyID,UserID,BorrowStatus)
WHERE
	(BookCopyID IS NOT NULL) AND (UserID IS NOT NULL) AND (BorrowStatus = 1);
-----------------------------------------------------------------------------------------------------

-- Fines
CREATE TABLE Fines
(
  FineID BIGINT NOT NULL IDENTITY(1,1),
  UserID BIGINT NOT NULL,
  BorrowID BIGINT NOT NULL,
  FineAmount DECIMAL NOT NULL,
  FineStatus BIT NOT NULL,

  CONSTRAINT PK_FineID PRIMARY KEY CLUSTERED(FineID),
  CONSTRAINT FK_Fines_UserID FOREIGN KEY(UserID) REFERENCES Users(UserID),
  CONSTRAINT FK_Fines_BorrowID FOREIGN KEY(BorrowID) REFERENCES Borrowing(BorrowID),
  CONSTRAINT UQ_UserID_BorrowID UNIQUE(UserID,BorrowID)
);

ALTER TABLE Fines
ADD CONSTRAINT DF_FineStatus DEFAULT 1 FOR FineStatus;
---------------------------------------------------------

-- Accounts
CREATE TABLE Accounts
(
	AccountID BIGINT NOT NULL IDENTITY(1,1),
	UserName NVARCHAR(200) NOT NULL,
	Password NVARCHAR(30) NOT NULL,
	Permission SMALLINT NOT NULL,

	CONSTRAINT PK_AccountID PRIMARY KEY CLUSTERED(AccountID),
	CONSTRAINT UQ_Password UNIQUE(Password)
);
-------------------------------------------------------

-- Errors 
CREATE TABLE Errors
(
	ErrorID BIGINT NOT NULL IDENTITY(1,1),
	TableName NVARCHAR(30) NOT NULL,
	MessageError NVARCHAR(MAX) NOT NULL,
	ErrorDateTime DATETIME2(0) NOT NULL DEFAULT GETDATE(), 
	StackTrace NVARCHAR(MAX) NULL,

	CONSTRAINT PK_ErrorID PRIMARY KEY CLUSTERED(ErrorID)
);
---------------------------------------------------

-- Logins
CREATE TABLE Logins
(
	LoginID BIGINT NOT NULL IDENTITY(1,1),
	UserName NVARCHAR(200) NOT NULL,
	LoginDateTime DATETIME2(0) NOT NULL,
	LogoutDateTime DATETIME2(0) NULL,

	CONSTRAINT PK_LoginID PRIMARY KEY CLUSTERED(LoginID)
);

