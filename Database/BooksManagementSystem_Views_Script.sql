CREATE VIEW MasterBooksAndAuthorsView
AS
SELECT 
	BA.BAID AS ID ,A.AuthorName,B.Title AS BookName, BA.Book_Author_Status AS Status
FROM 
	Books_Authors BA
JOIN
	Books B
ON
	BA.BookID = B.BookID
JOIN 
	Authors A
ON
	BA.AuthorID = A.AuthorID;


CREATE VIEW MasterCategoriesView AS
SELECT 
	C.CategoryID AS '„⁄—› «·’‰›',
	C.CategoryName AS '«”„ «·’‰›',	
	CASE
		WHEN C.CategoryStatus = 1 THEN '‰‘ÿ'
		WHEN C.CategoryStatus = 0 THEN '€Ì— ‰‘ÿ'
		ELSE '€Ì— „⁄—Ê›'
	END AS '«·Õ«·…'
	FROM Categories C;

CREATE VIEW MasterBooksAndBookCopiesView AS
SELECT 
	BC.BookCopyID, B.Title AS BookName, BC.CopyStatus, BC.RecordStatus
FROM
	Books B
JOIN 
	BookCopies BC
ON
	B.BookID = BC.BookID
	

CREATE VIEW MasterReservationsView AS
SELECT 
	R.ReservationID, U.UserName, B.Title, R.BookCopyID, R.ReservationDate,
	CASE
		WHEN R.ReservationStatus = 0 THEN '„⁄·ﬁ'
		WHEN R.ReservationStatus = 1 THEN '«ﬂ „·'
		ELSE '€Ì— „⁄—Ê›'
	END AS ReservationStatus,

		CASE
		WHEN R.RecordStatus = 1 THEN '‰‘ÿ'
		WHEN R.RecordStatus = 0 THEN '€Ì— ‰‘ÿ'
		ELSE '€Ì— „⁄—Ê›'
	END AS RecordStatus
FROM
	Reservations R
JOIN
	Users U
ON
	R.UserID = U.UserID
JOIN
	BookCopies BC
ON
	R.BookCopyID = BC.BookCopyID
JOIN
	Books B
ON
	BC.BookID = B.BookID;


CREATE VIEW MasterBorrowingView AS
SELECT 
	BO.BorrowID, U.UserName, BC.BookCopyID, B.Title, BO.BorrowingDate, BO.DueDate, BO.ActualReturnDate, 

	CASE
		WHEN BO.BorrowStatus = 1 THEN '‰‘ÿ'
		WHEN BO.BorrowStatus = 0 THEN '€Ì— ‰‘ÿ'
		ELSE '€Ì— „⁄—Ê›'

	END AS BorrowStatus
FROM
	Borrowing Bo
JOIN
	Users U
ON
	BO.UserID = U.UserID
JOIN
	BookCopies BC
ON
	BO.BookCopyID = BC.BookCopyID
JOIN
	Books B
ON
	BC.BookID = B.BookID;


CREATE VIEW MasterFinesView AS
SELECT 
	F.FineID, U.UserName,Bo.BorrowID,BC.BookCopyID,B.Title, F.FineAmount,
	CASE
		WHEN F.FineStatus = 0 THEN '·„ Ìœ›⁄'
		WHEN F.FineStatus = 1 THEN ' „ «·œ›⁄'
		ELSE '€Ì— „⁄—Ê›'
	END AS FineStatus
FROM
	Fines F
JOIN
	Users U
ON
	F.UserID = U.UserID
JOIN
	Borrowing Bo
ON
	F.BorrowID = Bo.BorrowID
JOIN
	BookCopies BC
ON
	Bo.BookCopyID = BC.BookCopyID
JOIN
	Books B
ON
	BC.BookID = B.BookID;


CREATE VIEW MasterActiveBooksAndCategories AS
SELECT  
	B.BookID AS '„⁄—› «·ﬂ «»',
	B.Title AS '«·⁄‰Ê«‰',
	B.ISBN,
	B.Publisher AS ' «—ÌŒ «·‰‘— ',
	C.CategoryName AS '’‰› «·ﬂ «»',
	B.AdditionalDetials AS ' ›«’Ì· «÷«›Ì…'
FROM Books B
JOIN
	Categories C
ON
	B.CategoryID = C.CategoryID
WHERE B.BookStatus = 1;

CREATE VIEW MasterInActiveBooksAndCategories AS
SELECT  
	B.BookID AS '„⁄—› «·ﬂ «»',
	B.Title AS '«·⁄‰Ê«‰',
	B.ISBN,
	B.Publisher AS ' «—ÌŒ «·‰‘— ',
	C.CategoryName AS '’‰› «·ﬂ «»',
	B.AdditionalDetials AS ' ›«’Ì· «÷«›Ì…'
FROM Books B
JOIN
	Categories C
ON
	B.CategoryID = C.CategoryID
WHERE B.BookStatus = 0;

CREATE VIEW MasterBooksAndCategoriesView AS
SELECT  
	B.BookID AS '„⁄—› «·ﬂ «»',
	B.Title AS '«·⁄‰Ê«‰',
	B.ISBN,
	B.Publisher AS ' «—ÌŒ «·‰‘—',
	C.CategoryName AS '’‰› «·ﬂ «»',
	B.AdditionalDetials AS ' ›«’Ì· «÷«›Ì…',
	CASE 
		WHEN B.BookStatus = 1 THEN '‰‘ÿ'
		WHEN B.BookStatus = 0 THEN '€Ì— ‰‘ÿ'
		ELSE '€Ì— „⁄—Ê›'
	END AS '«·Õ«·…'
FROM Books B
JOIN
	Categories C
ON
	B.CategoryID = C.CategoryID;

CREATE VIEW MasterAuthorsView AS
SELECT 
	A.AuthorID AS '„⁄—› «·„ƒ·›',
	A.AuthorName AS '«”„ «·„ƒ·›',
	A.Phone AS '—ﬁ„ «·Â« ›',
	A.Email AS '«·»—Ìœ «·«·ﬂ —Ê‰Ì',
	CASE
		WHEN A.AuthorStatus = 1 THEN '‰‘ÿ'
		WHEN A.AuthorStatus = 0 THEN '€Ì— ‰‘ÿ'
		ELSE '€Ì— „⁄—Ê›'
	END AS '«·Õ«·…'
	FROM Authors A;

CREATE VIEW MasterUsersView AS
SELECT 
	U.UserID AS '„⁄—› «·„” Œœ„',
	U.UserName AS '«”„ «·„” Œœ„',
	U.Phone AS '—ﬁ„ «·Â« ›',
	U.Email AS '«·»—Ìœ «·≈·ﬂ —Ê‰Ì',
	CASE
		WHEN U.UserStatus = 1 THEN '‰‘ÿ' 
		WHEN U.UserStatus = 0 THEN '€Ì— ‰‘ÿ'
	END AS '«·Õ«·…'
FROM 
	Users U;


	-- Â–« «·«” ⁄·«„ ⁄·Ï ‘«‰ Ì „ ⁄—÷ «·«” ⁄«—… «·Ì Ì—Ìœ «·„” Œœ„ œ›⁄ «·€—«„… ⁄·ÌÂ« ÊÂÌ «’·« ·Ì” 
-- „ÊÃÊœ… ÷„‰ ÃœÊ· «·€—«„«  Õ Ï „” Œœ„ «·‰Ÿ«„ „«Ì ‘   «Ê „«ÌÕ›Ÿ „«ÂÊ —ﬁ„ «·«” ⁄«—… 
-- Ì⁄‰Ì «” ⁄·«„ –ﬂÌ Ì”«⁄œ „” Œœ„ «·‰Ÿ«„ «·⁄„· Ê«· —ﬂÌ“ ⁄·Ï «œŒ«· «·»Ì«‰«  ›ﬁÿ
SELECT 
	Bo.BorrowID
FROM
	Borrowing Bo
JOIN
	Users U
ON
	BO.UserID = U.UserID
WHERE Bo.BorrowID NOT IN(SELECT BorrowID FROM Fines WHERE UserID = 1)
	