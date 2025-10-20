-- гсйзАгЦ Мзяж гАДсн гАЦйгми
CREATE VIEW  MasterBooksCopiesFreeSpace  AS
SELECT 
	BC.BookCopyID AS 'Цзящ гАДсни', 
	B.Title AS 'гсЦ гАъйгх',
	CASE
		WHEN BC.CopyStatus = 0 THEN 'Цйгми'
		ELSE 'шМя ЦзяФщ'
	END AS 'гАмгАи'
FROM 
	BookCopies BC
JOIN
	Books B
ON
	BC.BookID = B.BookID
WHERE
	BC.CopyStatus = 0;

-- гсйзАгЦ Мзяж гАДсн гАЦсйзгяи
CREATE VIEW MasterBooksCopiesBorrowed AS
SELECT 
	BC.BookCopyID AS 'Цзящ гАДсни', 
	B.Title AS 'гсЦ гАъйгх',
	CASE
		WHEN BC.CopyStatus = 1 THEN 'Цсйзгяи'
		ELSE 'шМя ЦзяФщ'
	END AS 'гАмгАи'
FROM 
	BookCopies BC
JOIN
	Books B
ON
	BC.BookID = B.BookID
WHERE
	BC.CopyStatus = 1;

-- зяж гАДсн гАЦйцняи
CREATE VIEW MasterBooksCopiesTheLate AS
SELECT 
	Bo.BookCopyID AS 'ячЦ гАДсни',
	U.UserName AS 'гсЦ гАЦсйзМя',
	B.Title AS 'гсЦ гАъйгх',
	Bo.DueDate AS 'йгяМн гАгялгз гАЦйФчз',
	CASE
		WHEN 	Bo.ActualReturnDate IS NULL THEN 'АЦ Ммоо'
	END AS 'йгяМн гАгялгз гАщзАМ'
FROM
	Borrowing Bo
JOIN
	BookCopies BC
ON
	Bo.BookCopyID = BC.BookCopyID
JOIN
	Books B
ON
	BC.BookID = B.BookID
JOIN
	Users U
ON
	Bo.UserID = U.UserID
WHERE 
	(Bo.ActualReturnDate IS NULL);

-- зяж гАДсн гАгъкя млргП
CREATE VIEW MasterBookCopyMaxReservation AS
SELECT 
	R.BookCopyID AS 'ячЦ гАДсни',
	B.Title AS 'гсЦ гАъйгх',
	COUNT(R.BookCopyID) AS 'зоо гАмлр'
FROM
	Reservations R
JOIN
	BookCopies BC
ON
	R.BookCopyID = BC.BookCopyID
JOIN
	Books B
ON
	BC.BookID = B.BookID
GROUP BY R.BookCopyID, B.Title
HAVING COUNT(R.BookCopyID) = 
(
SELECT 
	MAX(MaxReservation.[зоо гАмлр])
FROM
(
SELECT 
	COUNT(R.BookCopyID) AS 'зоо гАмлр'
FROM
	Reservations R
JOIN
	BookCopies BC
ON
	R.BookCopyID = BC.BookCopyID
JOIN
	Books B
ON
	BC.BookID = B.BookID
GROUP BY R.BookCopyID, B.Title
)MaxReservation
);

-- зяж гАДсн гАгчА млргП
CREATE VIEW MasterBookCopyMinReservation AS
SELECT 
	R.BookCopyID AS 'ячЦ гАДсни',
	B.Title AS 'гсЦ гАъйгх',
	COUNT(R.BookCopyID) AS 'зоо гАмлр'
FROM
	Reservations R
JOIN
	BookCopies BC
ON
	R.BookCopyID = BC.BookCopyID
JOIN
	Books B
ON
	BC.BookID = B.BookID
GROUP BY R.BookCopyID, B.Title
HAVING COUNT(R.BookCopyID) = 
(
SELECT 
	MIN(MinReservation.[зоо гАмлр])
FROM
(
SELECT 
	COUNT(R.BookCopyID) AS 'зоо гАмлр'
FROM
	Reservations R
JOIN
	BookCopies BC
ON
	R.BookCopyID = BC.BookCopyID
JOIN
	Books B
ON
	BC.BookID = B.BookID
GROUP BY R.BookCopyID, B.Title
)MinReservation
);

-- зяж гАгъкя Дсн Аъйх ЦзМДи
CREATE VIEW MasterBookCopiesMax AS 
SELECT	
	B.Title AS 'гсЦ гАъйгх',
	COUNT(BC.BookID) AS 'зоо гАДсн'
FROM
	BookCopies BC
JOIN
	Books B
ON
	BC.BookID = B.BookID
GROUP BY B.Title
HAVING COUNT(BC.BookID) = 
(
	SELECT 	
		MAX(MaxBookCopies.[зоо гАДсн]) AS 'зоо гАДсн'
	FROM
	(
		SELECT	
			COUNT(BC.BookID) AS 'зоо гАДсн'
		FROM
			BookCopies BC
		JOIN
			Books B
		ON
			BC.BookID = B.BookID
		GROUP BY B.Title
	)MaxBookCopies
);

-- зяж гАгчА Дсн Аъйх ЦзМДи
CREATE VIEW MasterBookCopiesMin AS
SELECT	
	B.Title AS 'гсЦ гАъйгх',
	COUNT(BC.BookID) AS 'зоо гАДсн'
FROM
	BookCopies BC
JOIN
	Books B
ON
	BC.BookID = B.BookID
GROUP BY B.Title
HAVING COUNT(BC.BookID) = 
(
	SELECT 	
		MIN(MinBookCopies.[зоо гАДсн]) AS 'зоо гАДсн'
	FROM
	(
		SELECT	
			COUNT(BC.BookID) AS 'зоо гАДсн'
		FROM
			BookCopies BC
		JOIN
			Books B
		ON
			BC.BookID = B.BookID
		GROUP BY B.Title
	)MinBookCopies
)

-- зяж гАгъкя ЦдАщМД йцАМщгП
CREATE VIEW MasterAuthorsTheBooksMax AS
SELECT 	
	A.AuthorName AS 'гсЦ гАЦдАщ',
	COUNT(BA.AuthorID) AS 'зоо гАъйх гАМ чгЦ хйцАМщЕг'
FROM
	Books_Authors BA
JOIN
	Authors A
ON
	BA.AuthorID = A.AuthorID
JOIN	
	Books B
ON
	BA.BookID = B.BookID
GROUP BY A.AuthorName
HAVING COUNT(BA.AuthorID) = 
(
SELECT 
	MAX(MaxAuthor.[зоо гАъйх гАМ чгЦ хйцАМщЕг])
FROM
(
SELECT 	
	COUNT(BA.AuthorID) AS 'зоо гАъйх гАМ чгЦ хйцАМщЕг'
FROM
	Books_Authors BA
JOIN
	Authors A
ON
	BA.AuthorID = A.AuthorID
JOIN	
	Books B
ON
	BA.BookID = B.BookID
GROUP BY A.AuthorName
)MaxAuthor
);

-- зяж гАгчА ЦдАщМД йцАМщгП
CREATE VIEW MasterAuthorsTheBooksMin AS
SELECT 	
	A.AuthorName AS 'гсЦ гАЦдАщ',
	COUNT(BA.AuthorID) AS 'зоо гАъйх гАМ чгЦ хйцАМщЕг'
FROM
	Books_Authors BA
JOIN
	Authors A
ON
	BA.AuthorID = A.AuthorID
JOIN	
	Books B
ON
	BA.BookID = B.BookID
GROUP BY A.AuthorName
HAVING COUNT(BA.AuthorID) = 
(
SELECT 
	MIN(MinAuthor.[зоо гАъйх гАМ чгЦ хйцАМщЕг])
FROM
(
SELECT 	
	COUNT(BA.AuthorID) AS 'зоо гАъйх гАМ чгЦ хйцАМщЕг'
FROM
	Books_Authors BA
JOIN
	Authors A
ON
	BA.AuthorID = A.AuthorID
JOIN	
	Books B
ON
	BA.BookID = B.BookID
GROUP BY A.AuthorName
)MinAuthor
);

-- зяж лЦМз йслМАгй гАонФА гАЛ гАДыгЦ ФгАняФл ЦД гАДыгЦ
CREATE VIEW MasterAllLogins AS
SELECT 
	L.LoginID AS 'Цзящ гАйслМА',
	L.UserName AS 'гсЦ гАЦсйноЦ',
	L.LoginDateTime AS 'йгяМн ФФчй йслМА гАонФА',
	L.LogoutDateTime AS 'йгяМн ФФчй йслМА гАняФл'
FROM
	Logins L;