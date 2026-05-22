USE AbsoluteCinema
GO
CREATE TABLE Users (
    id INT PRIMARY KEY IDENTITY(1,1),
    username VARCHAR(MAX) NULL,
    password VARCHAR(MAX) NULL,
    role VARCHAR(MAX) NULL,
    status VARCHAR(MAX) NULL,
    RegDate DATE NULL
);
CREATE TABLE Movies (
id INT PRIMARY KEY IDENTITY(1,1),
movie_id VARCHAR(MAX) NULL,
movie_name NVARCHAR(MAX) NULL,
genre NVARCHAR(MAX) NULL,
duration INT NULL,
release_date DATE,
description NVARCHAR(MAX) NULL,
movie_img VARCHAR(MAX) NULL,
status VARCHAR(MAX) NULL,
create_date DATETIME NULL,
update_date DATE NULL,
delete_date DATE NULL
);
CREATE TABLE Rooms
(
    id INT PRIMARY KEY IDENTITY,
    room_name VARCHAR(50),
    total_rows INT,
    seats_per_row INT,
    status VARCHAR(20),
    create_date DATETIME
);
CREATE TABLE Seats
(
    id INT PRIMARY KEY IDENTITY,

    room_id INT,

    seat_name VARCHAR(10),

    seat_type VARCHAR(20),

    status VARCHAR(20),

    create_date DATETIME,

    FOREIGN KEY (room_id)
    REFERENCES Rooms(id)
);
INSERT INTO Seats(room_id, seat_name, seat_type, status, create_date)
VALUES
(1, 'A1', 'Normal', 'Available', GETDATE()),
(1, 'A2', 'Normal', 'Available', GETDATE()),
(1, 'A3', 'Normal', 'Broken', GETDATE()),
(1, 'B1', 'VIP', 'Available', GETDATE())
INSERT INTO Rooms
(room_name, total_rows, seats_per_row, status, create_date)
VALUES
('H1', 5, 6, 'Available', GETDATE())
ALTER TABLE Rooms
ADD delete_date DATETIME NULL
ALTER TABLE Rooms
ADD update_date DATETIME NULL
CREATE TABLE ShowTimes (
    id INT IDENTITY PRIMARY KEY,
    movie_id INT NOT NULL,
    room_id INT NOT NULL,
    show_date DATE NOT NULL,
    start_time TIME NOT NULL,
    end_time TIME NOT NULL,
    price DECIMAL(10,2) NOT NULL,
    status NVARCHAR(50) DEFAULT 'Active',
    created_at DATETIME DEFAULT GETDATE()
);
USE AbsoluteCinema
GO
CREATE TABLE Tickets (
    id INT IDENTITY PRIMARY KEY,
    showtime_id INT NOT NULL,
    staff_name NVARCHAR(100),
    total_price DECIMAL(18,2),
    created_date DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (showtime_id) REFERENCES ShowTimes(id)
);
CREATE TABLE TicketDetail (
    id INT IDENTITY PRIMARY KEY,
    ticket_id INT NOT NULL,
    seat_id INT NOT NULL,
    price DECIMAL(18,2),
);
CREATE TABLE BookedSeats
(
    id INT PRIMARY KEY IDENTITY,

    showtime_id INT NOT NULL,

    seat_id INT NOT NULL,

    status VARCHAR(20) DEFAULT 'Sold',

    create_date DATETIME DEFAULT GETDATE(),
);
CREATE TABLE FoodMenu (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100),
    Price DECIMAL(18,2),
    ImagePath NVARCHAR(255)
);
CREATE TABLE Orders (
    Id INT IDENTITY PRIMARY KEY,
    OrderDate DATETIME,
    Total DECIMAL(18,2)
);

CREATE TABLE OrderDetails (
    Id INT IDENTITY PRIMARY KEY,
    OrderId INT,
    FoodName NVARCHAR(100),
    Quantity INT,
    Price DECIMAL(18,2)
);

ALTER TABLE BuyTickets ALTER COLUMN movie_id INT