-- Схема бази даних HotelMaster (відповідає існуючій БД)
CREATE DATABASE IF NOT EXISTS hotelmaster_db
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE hotelmaster_db;

CREATE TABLE IF NOT EXISTS Users (
    user_id INT AUTO_INCREMENT PRIMARY KEY,
    username VARCHAR(50) NOT NULL UNIQUE,
    password_hash VARCHAR(255) NOT NULL,
    role ENUM('Admin', 'Receptionist') DEFAULT 'Receptionist'
);

CREATE TABLE IF NOT EXISTS Categories (
    category_id INT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(50) NOT NULL,
    description TEXT
);

CREATE TABLE IF NOT EXISTS Rooms (
    room_id INT AUTO_INCREMENT PRIMARY KEY,
    room_number VARCHAR(10) NOT NULL UNIQUE,
    category_id INT NOT NULL,
    status ENUM('Available', 'Occupied', 'Maintenance', 'Dirty') DEFAULT 'Available',
    price DECIMAL(10, 2) NOT NULL,
    FOREIGN KEY (category_id) REFERENCES Categories (category_id) ON DELETE RESTRICT
);

CREATE TABLE IF NOT EXISTS Guests (
    guest_id INT AUTO_INCREMENT PRIMARY KEY,
    full_name VARCHAR(100) NOT NULL,
    passport_data VARCHAR(50),
    phone VARCHAR(20) NOT NULL,
    email VARCHAR(100)
);

CREATE TABLE IF NOT EXISTS Bookings (
    booking_id INT AUTO_INCREMENT PRIMARY KEY,
    guest_id INT NOT NULL,
    room_id INT NOT NULL,
    check_in_date DATE NOT NULL,
    check_out_date DATE NOT NULL,
    total_amount DECIMAL(10, 2) NOT NULL,
    status ENUM('Reserved', 'Confirmed', 'Cancelled', 'Completed') DEFAULT 'Reserved',
    FOREIGN KEY (guest_id) REFERENCES Guests (guest_id) ON DELETE CASCADE,
    FOREIGN KEY (room_id) REFERENCES Rooms (room_id) ON DELETE RESTRICT
);

-- Тестові дані (пропускаються, якщо вже є записи)
INSERT IGNORE INTO Users (username, password_hash, role) VALUES
('admin', 'admin123', 'Admin'),
('reception', '1234', 'Receptionist');

-- Виправлення некоректних ролей (наприклад None або Reception)
UPDATE Users SET role = 'Admin' WHERE username = 'admin' AND role NOT IN ('Admin', 'Receptionist');
UPDATE Users SET role = 'Receptionist' WHERE role IS NULL OR role = '' OR role IN ('None', 'Reception');

INSERT IGNORE INTO Categories (category_id, name, description) VALUES
(1, 'Standard', 'Звичайний одномісний номер'),
(2, 'Double', 'Двомісний номер з одним великим ліжком'),
(3, 'Suite', 'Номер класу Люкс із покращеним плануванням');

INSERT IGNORE INTO Rooms (room_number, category_id, status, price) VALUES
('101', 1, 'Available', 1000.00),
('102', 1, 'Dirty', 1000.00),
('201', 2, 'Available', 1500.00),
('202', 2, 'Occupied', 1500.00),
('301', 3, 'Available', 2500.00);

INSERT IGNORE INTO Guests (full_name, passport_data, phone, email) VALUES
('Колосов Микола Костянтинович', 'АА123456', '+380501234567', 'Kolosov@example.com');

INSERT IGNORE INTO Bookings (guest_id, room_id, check_in_date, check_out_date, total_amount, status) VALUES
(1, 4, '2026-04-01', '2026-04-05', 6000.00, 'Confirmed');
