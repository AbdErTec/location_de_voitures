CREATE DATABASE IF NOT EXISTS loc_voituresDB;
USE loc_voituresDB;


CREATE TABLE IF NOT EXISTS `users` (
    UserId INT PRIMARY KEY AUTO_INCREMENT,
    Email VARCHAR(255) NOT NULL UNIQUE,
    FirstName VARCHAR(100) NOT NULL,
    LastName VARCHAR(100) NOT NULL,
    PasswordHash VARCHAR(255) NOT NULL,
    CreatedDate DATETIME NOT NULL DEFAULT NOW(),
    Role ENUM('Admin', 'Employee', 'Client') NOT NULL
);

CREATE TABLE IF NOT EXISTS employees (
    EmployeeId INT PRIMARY KEY AUTO_INCREMENT,
    UserId INT NOT NULL UNIQUE,
    HireDate DATETIME NOT NULL,
    FOREIGN KEY (UserId) REFERENCES `users`(Id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS clients (
    ClientId INT PRIMARY KEY AUTO_INCREMENT,
    UserId INT NOT NULL UNIQUE,
    Phone VARCHAR(20),
    CIN VARCHAR(50),
    FOREIGN KEY (UserId) REFERENCES `users`(Id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS cars (
    CarId INT PRIMARY KEY AUTO_INCREMENT,
    Brand VARCHAR(100) NOT NULL,
    Model VARCHAR(100) NOT NULL,
    LicensePlate VARCHAR(20) NOT NULL UNIQUE,
    ImagePath VARCHAR (255) DEFAULT NULL
    `Year` INT NOT NULL,
    DailyPrice DECIMAL(10, 2) NOT NULL,
    `Status` ENUM('Available', 'Rented', 'Maintenance', 'Reserved') NOT NULL DEFAULT 'Available'
);

CREATE TABLE IF NOT EXISTS rentals (
    RentalId INT PRIMARY KEY AUTO_INCREMENT,
    CarId INT NOT NULL,
    ClientId INT NOT NULL,
    StartDate DATETIME NOT NULL,
    EndDate DATETIME NOT NULL,
    CreatedDate DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    `Status` ENUM('Pending', 'Confirmed', 'Active', 'Completed', 'Cancelled') NOT NULL DEFAULT 'Pending',
    TotalPrice DECIMAL(10, 2),
    FOREIGN KEY (CarId) REFERENCES cars (CarId),
    FOREIGN KEY (ClientId) REFERENCES clients (ClientId) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS maintenance (
    MaintenanceId INT PRIMARY KEY AUTO_INCREMENT,
    CarId INT NOT NULL,
    MaintenanceType VARCHAR(100) NOT NULL,
    Description TEXT,
    Mileage INT NOT NULL,
    ScheduledDate DATETIME,
    CompleteDate DATETIME,
    CreatedDate DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    `Status` ENUM('Scheduled', 'In Progress', 'Completed', 'Cancelled') NOT NULL DEFAULT 'Scheduled',
    Cost DECIMAL(10, 2),
    FOREIGN KEY (CarId) REFERENCES cars (CarId) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS payments (
    PaymentId INT PRIMARY KEY AUTO_INCREMENT,
    RentalId INT NOT NULL,
    PaymentMethod VARCHAR(100) NOT NULL,
    Amount decimal(10,2) NOT NULL; 
    PaymentStatus ENUM('Pending', 'Completed', 'Failed', 'Refunded') NOT NULL DEFAULT 'Pending',
    PaymentDate DATETIME,
    Notes TEXT,
    CreatedDate DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (RentalId) REFERENCES rentals(RentalId) ON DELETE CASCADE
);


-- SEED ADMIN 

INSERT INTO `users` (Email, FirstName, LastName, PasswordHash, Role)
VALUES ('admin@carrentaldb.com', 'Admin', 'System', 'Admin123!', 'Admin');