CREATE DATABASE LibraryDB;
USE LibraryDB;

CREATE TABLE Categories (
    CategoryID          INT IDENTITY(1,1) PRIMARY KEY,
    Name        NVARCHAR(100) NOT NULL UNIQUE,
    Description NVARCHAR(300)
);

CREATE TABLE Books (
    BookID          INT IDENTITY(1,1) PRIMARY KEY,
    Title           NVARCHAR(200) NOT NULL,
    Author             NVARCHAR(100) NOT NULL,
    Genre              NVARCHAR(100),
    PublicationYear    INT,
    AvailabilityStatus NVARCHAR(20) NOT NULL DEFAULT 'Available',
    CONSTRAINT CK_AvailabilityStatus CHECK (AvailabilityStatus IN ('Available','Borrowed','Reserved')),
    CategoryID         INT NULL,
    CONSTRAINT FK_Books_Categories FOREIGN KEY (CategoryID) REFERENCES Categories(CategoryID)
);

CREATE TABLE Members (
    MembersID        INT IDENTITY(1,1) PRIMARY KEY,
    Name             NVARCHAR(100) NOT NULL,
    Contact          NVARCHAR(50),
    MembershipType   NVARCHAR(20) NOT NULL
        CONSTRAINT CK_MembershipType CHECK (MembershipType IN ('Student','Teacher','Visitor')),
    RegistrationDate DATE NOT NULL
);

CREATE TABLE MemberBook (
    MemberBookID  INT IDENTITY(1,1) PRIMARY KEY,
    MembersID      INT NOT NULL,
    BookID        INT NOT NULL,
    BorrowingDate DATE NOT NULL,
    DueDate       DATE NOT NULL,
    ReturnDate    DATE ,   
    CONSTRAINT FK_MB_Members FOREIGN KEY (MembersID) REFERENCES Members(MembersID),
    CONSTRAINT FK_MB_Books   FOREIGN KEY (BookID)    REFERENCES Books(BookID)
);

CREATE TABLE LibraryStaff (
    ID              INT IDENTITY(1,1) PRIMARY KEY,
    Name            NVARCHAR(100) NOT NULL,
    Contact         NVARCHAR(50),
    AssignedSection NVARCHAR(100),
    EmploymentDate  DATE NOT NULL
);

CREATE TABLE Reservations (
    ReservationsID  INT IDENTITY(1,1) PRIMARY KEY,
    MemberID        INT NOT NULL,
    BookID          INT NOT NULL,
    ReservationDate DATE NOT NULL,
    Status          NVARCHAR(20) NOT NULL
        CONSTRAINT CK_Status CHECK (Status IN ('Pending','Cancelled','Completed')),
    CONSTRAINT FK_Res_Members FOREIGN KEY (MemberID) REFERENCES Members(MembersID),
    CONSTRAINT FK_Res_Books   FOREIGN KEY (BookID)   REFERENCES Books(BookID)
);

CREATE TABLE FinancialFines (
    FinancialFinesID  INT IDENTITY(1,1) PRIMARY KEY,
    MemberID      INT NOT NULL,
    Amount        DECIMAL(10,2) NOT NULL,
    PaymentStatus NVARCHAR(10) NOT NULL
        CONSTRAINT CK_PaymentStatus CHECK (PaymentStatus IN ('Paid','Unpaid')),
    CONSTRAINT FK_Fines_Members FOREIGN KEY (MemberID) REFERENCES Members(MembersID)
);


INSERT INTO Categories (Name, Description) VALUES
('Technology',      'Computer science and IT books'),
('Science Fiction', 'Futuristic and imaginative fiction'),
('Programming',     'Programming languages and software development'),
('History',         'Historical books'),
('Fiction',         'Novels and stories');

INSERT INTO Books (Title, Author, Genre, PublicationYear, AvailabilityStatus, CategoryID) VALUES
('Database Fundamentals', 'Ahmed Hassan',  'Technology',      2020, 'Available', 1),  
('SQL for Beginners',     'John Smith',    'Technology',      2019, 'Borrowed',  1),  
('C# Programming',        'Mark Allen',    'Programming',     2021, 'Available', 3),  
('Dune',                  'Frank Herbert', 'Science Fiction', 1965, 'Borrowed',  2),  
('Clean Code',            'Robert Martin', 'Programming',     2008, 'Available', 3),  
('Foundation',            'Isaac Asimov',  'Science Fiction', 1951, 'Available', 2); 

INSERT INTO Members (Name, Contact, MembershipType, RegistrationDate) VALUES
('Ali',    '0791111111', 'Student', '2025-01-01'),  
('Sara',   '0792222222', 'Teacher', '2025-01-01'), 
('Khaled', '0793333333', 'Visitor', '2024-03-15'),  
('Lina',   '0794444444', 'Student', '2024-07-20'),  
('Yousef', '0795555555', 'Student', '2023-11-05');  

INSERT INTO MemberBook (MembersID, BookID, BorrowingDate, DueDate, ReturnDate) VALUES
(1, 2, '2024-01-02', '2024-01-16', '2024-01-14'),  
(2, 2, '2024-01-05', '2024-01-19', '2024-01-25'),  
(3, 2, '2024-02-01', '2024-02-15', '2024-02-10'),
(4, 2, '2024-03-01', '2024-03-15', '2024-03-20'),  
(1, 3, '2024-04-01', '2024-04-15', '2024-04-12'),  
(5, 3, '2024-05-01', '2024-05-15', NULL),          
(2, 4, '2024-01-08', '2024-01-22', NULL),          
(3, 1, '2024-06-01', '2024-06-15', '2024-06-18');   

INSERT INTO LibraryStaff (Name, Contact, AssignedSection, EmploymentDate) VALUES
('Hamza',  '0781111111', 'Technology',      '2020-02-01'),
('Rania',  '0782222222', 'Science Fiction', '2021-05-10'),
('Omar K', '0783333333', 'Programming',     '2019-09-15'),
('Dina',   '0784444444', 'History',         '2022-01-20'),
('Sami',   '0785555555', 'Fiction',         '2023-03-03');

INSERT INTO Reservations (MemberID, BookID, ReservationDate, Status) VALUES
(1, 4, '2024-08-01', 'Pending'),
(2, 5, '2024-08-03', 'Completed'),
(3, 6, '2024-08-05', 'Cancelled'),
(1, 1, '2024-09-01', 'Pending'),
(4, 3, '2024-09-10', 'Completed');

INSERT INTO FinancialFines (MemberID, Amount, PaymentStatus) VALUES
(2, 5.00,  'Paid'),
(4, 7.50,  'Unpaid'),
(3, 3.00,  'Unpaid'),
(1, 2.00,  'Paid'),
(5, 10.00, 'Unpaid');


SELECT * FROM Members
WHERE RegistrationDate = '2025-01-01';

SELECT * FROM Books
WHERE Title = 'Database Fundamentals';

ALTER TABLE Members ADD Email NVARCHAR(100) NULL;

INSERT INTO Members (Name, Contact, MembershipType, RegistrationDate, Email)
VALUES ('Omar', '9876543210', 'Student', '2024-06-05', 'Omar@gmail.com');

SELECT DISTINCT m.*
FROM Members m
JOIN Reservations r ON r.MemberID = m.MembersID;

SELECT DISTINCT m.MembersID, m.Name
FROM Members m
JOIN MemberBook mb ON mb.MembersID = m.MembersID
JOIN Books b       ON b.BookID = mb.BookID
WHERE b.Title = 'SQL for Beginners';

SELECT DISTINCT m.MembersID, m.Name
FROM Members m
JOIN MemberBook mb ON mb.MembersID = m.MembersID
JOIN Books b       ON b.BookID = mb.BookID
WHERE b.Title = 'C# Programming'
  AND mb.ReturnDate IS NOT NULL;

SELECT DISTINCT m.MembersID, m.Name
FROM Members m
JOIN MemberBook mb ON mb.MembersID = m.MembersID
WHERE mb.ReturnDate > mb.DueDate;

SELECT b.BookID, b.Title, COUNT(*) AS TimesBorrowed
FROM Books b
JOIN MemberBook mb ON mb.BookID = b.BookID
GROUP BY b.BookID, b.Title
HAVING COUNT(*) > 3;

SELECT DISTINCT m.MembersID, m.Name, mb.BorrowingDate
FROM Members m
JOIN MemberBook mb ON mb.MembersID = m.MembersID
WHERE mb.BorrowingDate BETWEEN '2024-01-01' AND '2024-01-10';

SELECT COUNT(*) AS TotalBooks FROM Books;

SELECT DISTINCT m.MembersID, m.Name, b.Title
FROM Members m
JOIN MemberBook mb ON mb.MembersID = m.MembersID
JOIN Books b       ON b.BookID = mb.BookID
WHERE mb.ReturnDate IS NULL;

SELECT DISTINCT m.MembersID, m.Name, b.Title
FROM Members m
JOIN MemberBook mb ON mb.MembersID = m.MembersID
JOIN Books b       ON b.BookID = mb.BookID
JOIN Categories c  ON c.CategoryID = b.CategoryID
WHERE c.Name = 'Science Fiction';
