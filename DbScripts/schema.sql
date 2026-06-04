-- MySQL Database Schema for Hotel Booking Website (Booking.com Inspired)
-- Drop tables in reverse order of foreign keys to avoid constraints errors

SET FOREIGN_KEY_CHECKS = 0;
DROP TABLE IF EXISTS `UserActivityLogs`;
DROP TABLE IF EXISTS `BookingHistory`;
DROP TABLE IF EXISTS `Offers`;
DROP TABLE IF EXISTS `Wishlist`;
DROP TABLE IF EXISTS `Reviews`;
DROP TABLE IF EXISTS `Payments`;
DROP TABLE IF EXISTS `Bookings`;
DROP TABLE IF EXISTS `HotelAmenities`;
DROP TABLE IF EXISTS `Amenities`;
DROP TABLE IF EXISTS `Rooms`;
DROP TABLE IF EXISTS `Hotels`;
DROP TABLE IF EXISTS `Users`;
DROP TABLE IF EXISTS `Roles`;
SET FOREIGN_KEY_CHECKS = 1;

-- 1. Roles Table
CREATE TABLE `Roles` (
    `Id` INT AUTO_INCREMENT PRIMARY KEY,
    `Name` VARCHAR(50) NOT NULL UNIQUE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 2. Users Table
CREATE TABLE `Users` (
    `Id` INT AUTO_INCREMENT PRIMARY KEY,
    `Username` VARCHAR(50) NOT NULL UNIQUE,
    `Email` VARCHAR(100) NOT NULL UNIQUE,
    `PasswordHash` VARCHAR(255) NOT NULL,
    `RoleId` INT NOT NULL,
    `Name` VARCHAR(100) NOT NULL,
    `Phone` VARCHAR(20) NULL,
    `CreatedAt` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (`RoleId`) REFERENCES `Roles`(`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 3. Hotels Table
CREATE TABLE `Hotels` (
    `Id` INT AUTO_INCREMENT PRIMARY KEY,
    `Name` VARCHAR(100) NOT NULL,
    `Description` TEXT NULL,
    `Address` VARCHAR(255) NOT NULL,
    `City` VARCHAR(100) NOT NULL,
    `State` VARCHAR(100) NOT NULL,
    `Country` VARCHAR(100) NOT NULL,
    `Rating` DECIMAL(3, 2) NOT NULL DEFAULT 0.0,
    `ContactNumber` VARCHAR(20) NULL,
    `Email` VARCHAR(100) NULL,
    `ImageUrl` VARCHAR(500) NULL,
    INDEX `idx_hotel_city` (`City`),
    INDEX `idx_hotel_name` (`Name`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 4. Rooms Table
CREATE TABLE `Rooms` (
    `Id` INT AUTO_INCREMENT PRIMARY KEY,
    `HotelId` INT NOT NULL,
    `RoomNumber` VARCHAR(20) NOT NULL,
    `RoomType` VARCHAR(50) NOT NULL,
    `Capacity` INT NOT NULL,
    `PricePerNight` DECIMAL(10, 2) NOT NULL,
    `IsAvailable` TINYINT(1) NOT NULL DEFAULT 1,
    `ImageUrl` VARCHAR(500) NULL,
    FOREIGN KEY (`HotelId`) REFERENCES `Hotels`(`Id`) ON DELETE CASCADE,
    INDEX `idx_room_hotel` (`HotelId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 5. Amenities Table
CREATE TABLE `Amenities` (
    `Id` INT AUTO_INCREMENT PRIMARY KEY,
    `Name` VARCHAR(50) NOT NULL UNIQUE,
    `Icon` VARCHAR(50) NULL -- FontAwesome or Lucide icon identifier
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 6. HotelAmenities Table (Many-to-Many Bridge)
CREATE TABLE `HotelAmenities` (
    `HotelId` INT NOT NULL,
    `AmenityId` INT NOT NULL,
    PRIMARY KEY (`HotelId`, `AmenityId`),
    FOREIGN KEY (`HotelId`) REFERENCES `Hotels`(`Id`) ON DELETE CASCADE,
    FOREIGN KEY (`AmenityId`) REFERENCES `Amenities`(`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 7. Bookings Table
CREATE TABLE `Bookings` (
    `Id` INT AUTO_INCREMENT PRIMARY KEY,
    `UserId` INT NOT NULL,
    `RoomId` INT NOT NULL,
    `CheckInDate` DATE NOT NULL,
    `CheckOutDate` DATE NOT NULL,
    `NumberOfGuests` INT NOT NULL,
    `TotalAmount` DECIMAL(10, 2) NOT NULL,
    `BookingStatus` VARCHAR(50) NOT NULL DEFAULT 'Pending', -- Pending, Confirmed, Cancelled
    `BookingDate` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    `ReferenceNumber` VARCHAR(50) NOT NULL UNIQUE,
    FOREIGN KEY (`UserId`) REFERENCES `Users`(`Id`),
    FOREIGN KEY (`RoomId`) REFERENCES `Rooms`(`Id`),
    INDEX `idx_booking_ref` (`ReferenceNumber`),
    INDEX `idx_booking_user` (`UserId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 8. Payments Table
CREATE TABLE `Payments` (
    `Id` INT AUTO_INCREMENT PRIMARY KEY,
    `BookingId` INT NOT NULL,
    `Amount` DECIMAL(10, 2) NOT NULL,
    `PaymentDate` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    `TransactionReference` VARCHAR(100) NOT NULL UNIQUE,
    `Status` VARCHAR(50) NOT NULL DEFAULT 'Pending', -- Pending, Success, Failed
    FOREIGN KEY (`BookingId`) REFERENCES `Bookings`(`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 9. Reviews Table
CREATE TABLE `Reviews` (
    `Id` INT AUTO_INCREMENT PRIMARY KEY,
    `UserId` INT NOT NULL,
    `HotelId` INT NOT NULL,
    `Rating` INT NOT NULL,
    `Comment` TEXT NULL,
    `ReviewDate` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT chk_rating CHECK (`Rating` >= 1 AND `Rating` <= 5),
    FOREIGN KEY (`UserId`) REFERENCES `Users`(`Id`) ON DELETE CASCADE,
    FOREIGN KEY (`HotelId`) REFERENCES `Hotels`(`Id`) ON DELETE CASCADE,
    INDEX `idx_review_hotel` (`HotelId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 10. Wishlist Table
CREATE TABLE `Wishlist` (
    `Id` INT AUTO_INCREMENT PRIMARY KEY,
    `UserId` INT NOT NULL,
    `HotelId` INT NOT NULL,
    `AddedAt` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UNIQUE KEY `uq_user_hotel` (`UserId`, `HotelId`),
    FOREIGN KEY (`UserId`) REFERENCES `Users`(`Id`) ON DELETE CASCADE,
    FOREIGN KEY (`HotelId`) REFERENCES `Hotels`(`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 11. Offers Table
CREATE TABLE `Offers` (
    `Id` INT AUTO_INCREMENT PRIMARY KEY,
    `CampaignName` VARCHAR(100) NOT NULL,
    `CouponCode` VARCHAR(50) NOT NULL UNIQUE,
    `DiscountPercentage` DECIMAL(5, 2) NOT NULL,
    `StartDate` DATETIME NOT NULL,
    `EndDate` DATETIME NOT NULL,
    `IsActive` TINYINT(1) NOT NULL DEFAULT 1
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 12. BookingHistory Table
CREATE TABLE `BookingHistory` (
    `Id` INT AUTO_INCREMENT PRIMARY KEY,
    `BookingId` INT NOT NULL,
    `Action` VARCHAR(100) NOT NULL, -- Created, StatusUpdate, Cancelled
    `ActionDate` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    `Details` TEXT NULL,
    FOREIGN KEY (`BookingId`) REFERENCES `Bookings`(`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 13. UserActivityLogs Table
CREATE TABLE `UserActivityLogs` (
    `Id` INT AUTO_INCREMENT PRIMARY KEY,
    `UserId` INT NULL,
    `Action` VARCHAR(255) NOT NULL,
    `Timestamp` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    `Details` TEXT NULL,
    FOREIGN KEY (`UserId`) REFERENCES `Users`(`Id`) ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ========================================================
-- Seed Data
-- ========================================================

-- Insert Roles
INSERT INTO `Roles` (`Id`, `Name`) VALUES (1, 'Admin'), (2, 'Customer');

-- Insert Initial Amenities
INSERT INTO `Amenities` (`Id`, `Name`, `Icon`) VALUES 
(1, 'Free Wi-Fi', 'wifi'),
(2, 'Swimming Pool', 'droplet'),
(3, 'Fitness Center', 'activity'),
(4, 'Free Parking', 'car'),
(5, 'Restaurant', 'utensils'),
(6, '24-Hour Front Desk', 'clock'),
(7, 'Room Service', 'concierge-bell'),
(8, 'Air Conditioning', 'wind'),
(9, 'Spa & Wellness', 'sparkles'),
(10, 'Pet Friendly', 'heart');

-- Insert Initial Offers
INSERT INTO `Offers` (`CampaignName`, `CouponCode`, `DiscountPercentage`, `StartDate`, `EndDate`, `IsActive`) VALUES 
('Welcome Discount', 'WELCOME10', 10.00, '2026-01-01 00:00:00', '2027-12-31 23:59:59', 1),
('Summer Bonanza', 'SUMMER15', 15.00, '2026-06-01 00:00:00', '2026-08-31 23:59:59', 1),
('Super Saver Deal', 'SAVER20', 20.00, '2026-01-01 00:00:00', '2026-12-31 23:59:59', 1);

-- Insert Indian Hotels (Seed data for SQL import fallback)
INSERT INTO `Hotels` (`Id`, `Name`, `Description`, `Address`, `City`, `State`, `Country`, `Rating`, `ContactNumber`, `Email`, `ImageUrl`) VALUES
(1, 'The Taj Mahal Palace', 'Mumbai\'s iconic landmark hotel overlooking the Gateway of India.', 'Apollo Bandar, Colaba', 'Mumbai', 'Maharashtra', 'India', 4.90, '+912266653366', 'tmhresv.bom@tajhotels.com', '/images/hotel1.jpg'),
(2, 'Taj Exotica Resort & Spa', 'A Mediterranean-inspired luxury resort in South Goa beach.', 'Calwaddo, Benaulim Beach', 'Goa', 'Goa', 'India', 4.70, '+918326683333', 'exotica.goa@tajhotels.com', '/images/hotel2.jpg'),
(3, 'The Leela Palace New Delhi', 'Traditional royal Indian hospitality with modern grandeur in Delhi.', 'Diplomatic Enclave, Chanakyapuri', 'New Delhi', 'Delhi', 'India', 4.80, '+911139501234', 'reservations@theleela.com', '/images/hotel3.jpg'),
(4, 'JW Marriott Hotel Bengaluru', 'Upscale rooms overlooking Cubbon Park in central Bangalore.', '24/1 Vittal Mallya Road', 'Bengaluru', 'Karnataka', 'India', 4.60, '+918067189999', 'jw.blr.resv@marriott.com', '/images/hotel1.jpg'),
(5, 'Caravela Beach Resort', 'A beachfront family resort on white sands of Varca Beach in South Goa.', 'Varca Beach, Salcete', 'Goa', 'Goa', 'India', 4.50, '+918326695000', 'reservations@caravelabeachresort.com', '/images/hotel2.jpg'),
(6, 'Taj Falaknuma Palace', 'A luxurious palace hotel perched 2,000 feet above Hyderabad, offering royal heritage experiences, manicured gardens, and classic Italian design.', 'Engine Bowli, Falaknuma', 'Hyderabad', 'Telangana', 'India', 4.90, '+914066298585', 'falaknuma.hyderabad@tajhotels.com', '/images/hotel3.jpg'),
(7, 'Rambagh Palace', 'Known as the \'Jewel of Jaipur\', this former residence of the Maharaja of Jaipur features heritage rooms, rich textures, and majestic gardens.', 'Bhawani Singh Road', 'Jaipur', 'Rajasthan', 'India', 4.90, '+911412385090', 'rambagh.jaipur@tajhotels.com', '/images/hotel1.jpg'),
(8, 'Taj Lake Palace', 'An iconic floating palace of white marble located in the middle of Lake Pichola. Accessible only by boat, offering stunning lake views and royal Butler service.', 'Lake Pichola', 'Udaipur', 'Rajasthan', 'India', 4.90, '+912942428800', 'lakepalace.udaipur@tajhotels.com', '/images/hotel2.jpg'),
(9, 'ITC Grand Chola', 'A massive luxury hotel designed to pay tribute to Chola dynasty architecture. Offering multiple swimming pools, world-renowned restaurants, and opulent rooms.', '63 Mount Road, Guindy', 'Chennai', 'Tamil Nadu', 'India', 4.80, '+914422200000', 'reservations.itcgrandchola@itchotels.in', '/images/hotel3.jpg'),
(10, 'Grand Hyatt Bolgatty', 'A waterfront resort located on Bolgatty Island in Kochi, overlooking the Vembanad Lake. Includes a grand convention center, luxury spa, and modern amenities.', 'Mulavukad, Bolgatty Island', 'Kochi', 'Kerala', 'India', 4.70, '+914842661234', 'kochi.grand@hyatt.com', '/images/hotel1.jpg'),
(11, 'Savoy - IHCL SeleQtions', 'A charming colonial-era heritage hotel nestled in the hills of Ooty. Features cozy fireplaces, English afternoon tea, and lush green lawns.', '77 Sylks Road', 'Ooty', 'Tamil Nadu', 'India', 4.60, '+914232244100', 'savoy.ooty@tajhotels.com', '/images/hotel2.jpg'),
(12, 'Blanket Hotel & Spa', 'A luxurious five-star resort nestled by the Attukad waterfalls, surrounded by tea gardens and misty hills. Features a wellness spa, an infinity pool, and guided tea plantation tours.', 'Attukad Waterfall Road', 'Munnar', 'Kerala', 'India', 4.80, '+914865263500', 'reservations@blanketmunnar.com', '/images/hotel2.jpg'),
(13, 'The Tamara Coorg', 'A luxury eco-resort spread across a 180-acre organic coffee plantation, perched on the cliffs of Kabbinakad. Offering private cottage decks overlooking the valley, outdoor yoga, and premium dining.', 'Kabbinakad Estate, Yevakapadi', 'Coorg', 'Karnataka', 'India', 4.90, '+918071077700', 'reservations.coorg@thetamara.com', '/images/hotel1.jpg'),
(14, 'Palais de Mahé - CGH Earth', 'A boutique heritage hotel in the French Quarter of Pondicherry. Featuring French colonial architecture, high ceilings, a courtyard pool, and traditional French-Tamil fusion cuisine.', '4 Rue de la Bussy', 'Pondicherry', 'Puducherry', 'India', 4.70, '+914132332201', 'palaisdemahe@cghearth.com', '/images/hotel3.jpg'),
(15, 'Grand Mercure Mysore', 'A premium upscale hotel situated in the historic city of Mysore, close to the Mysore Palace. Features a rooftop swimming pool, fine-dining restaurants, and views of the Chamundi Hills.', '2203 Nelson Mandela Road', 'Mysore', 'Karnataka', 'India', 4.60, '+918214002100', 'h9305-re@accor.com', '/images/hotel1.jpg');

-- Insert Hotel Amenities mapping
INSERT INTO `HotelAmenities` (`HotelId`, `AmenityId`) VALUES
(1, 1), (1, 2), (1, 3), (1, 5), (1, 6), (1, 7), (1, 9),
(2, 1), (2, 2), (2, 4), (2, 5), (2, 9), (2, 10),
(3, 1), (3, 2), (3, 3), (3, 5), (3, 6), (3, 8),
(4, 1), (4, 2), (4, 3), (4, 4), (4, 5), (4, 6),
(5, 1), (5, 2), (5, 4), (5, 5), (5, 8),
(6, 1), (6, 2), (6, 3), (6, 5), (6, 6), (6, 7), (6, 9),
(7, 1), (7, 2), (7, 3), (7, 4), (7, 5), (7, 6), (7, 7), (7, 9),
(8, 1), (8, 2), (8, 5), (8, 6), (8, 7), (8, 9),
(9, 1), (9, 2), (9, 3), (9, 4), (9, 5), (9, 6), (9, 7), (9, 9),
(10, 1), (10, 2), (10, 3), (10, 4), (10, 5), (10, 6), (10, 7), (10, 9),
(11, 1), (11, 4), (11, 5), (11, 6), (11, 7), (11, 9), (11, 10),
(12, 1), (12, 2), (12, 3), (12, 5), (12, 6), (12, 7), (12, 9),
(13, 1), (13, 3), (13, 4), (13, 5), (13, 6), (13, 7), (13, 9),
(14, 1), (14, 2), (14, 5), (14, 6), (14, 7),
(15, 1), (15, 2), (15, 3), (15, 4), (15, 5), (15, 6), (15, 7);

-- Insert Rooms
INSERT INTO `Rooms` (`Id`, `HotelId`, `RoomNumber`, `RoomType`, `Capacity`, `PricePerNight`, `IsAvailable`, `ImageUrl`) VALUES
(1, 1, '101', 'Standard Room', 2, 12000.00, 1, '/images/room-standard.jpg'),
(2, 1, '102', 'Deluxe King Room', 2, 18000.00, 1, '/images/room-deluxe.jpg'),
(3, 1, '201', 'Executive Suite', 4, 35000.00, 1, '/images/room-suite.jpg'),
(4, 2, '201A', 'Standard Room', 2, 10000.00, 1, '/images/room-standard.jpg'),
(5, 2, '202A', 'Deluxe King Room', 4, 16000.00, 1, '/images/room-deluxe.jpg'),
(6, 2, '301', 'Executive Suite', 6, 28000.00, 1, '/images/room-suite.jpg'),
(7, 3, '401', 'Standard Room', 2, 14000.00, 1, '/images/room-standard.jpg'),
(8, 3, '402', 'Deluxe King Room', 2, 22000.00, 1, '/images/room-deluxe.jpg'),
(9, 4, '501', 'Standard Room', 2, 9500.00, 1, '/images/room-standard.jpg'),
(10, 4, '502', 'Deluxe King Room', 4, 15000.00, 1, '/images/room-deluxe.jpg'),
(11, 5, '101B', 'Standard Room', 2, 7500.00, 1, '/images/room-standard.jpg'),
(12, 5, '102B', 'Deluxe King Room', 4, 12000.00, 1, '/images/room-deluxe.jpg'),
(13, 6, '101F', 'Palace Room', 2, 25000.00, 1, '/images/room-standard.jpg'),
(14, 6, '102F', 'Historical Suite', 2, 45000.00, 1, '/images/room-deluxe.jpg'),
(15, 6, '201F', 'Royal Suite', 4, 80000.00, 1, '/images/room-suite.jpg'),
(16, 7, '101R', 'Palace Room', 2, 30000.00, 1, '/images/room-standard.jpg'),
(17, 7, '102R', 'Historical Suite', 2, 55000.00, 1, '/images/room-deluxe.jpg'),
(18, 7, '201R', 'Grand Royal Suite', 4, 95000.00, 1, '/images/room-suite.jpg'),
(19, 8, '101L', 'Luxury Room', 2, 32000.00, 1, '/images/room-standard.jpg'),
(20, 8, '102L', 'Grand Royal Suite', 4, 75000.00, 1, '/images/room-suite.jpg'),
(21, 9, '101C', 'Executive Club', 2, 11000.00, 1, '/images/room-standard.jpg'),
(22, 9, '102C', 'Towers Room', 2, 15000.00, 1, '/images/room-deluxe.jpg'),
(23, 9, '201C', 'Chola Suite', 4, 28000.00, 1, '/images/room-suite.jpg'),
(24, 10, '101K', 'Standard Lake View', 2, 12000.00, 1, '/images/room-standard.jpg'),
(25, 10, '102K', 'Club Room', 2, 17000.00, 1, '/images/room-deluxe.jpg'),
(26, 10, '201K', 'Premium Villa', 4, 35000.00, 1, '/images/room-suite.jpg'),
(27, 11, '101S', 'Standard Cottage', 2, 8500.00, 1, '/images/room-standard.jpg'),
(28, 11, '102S', 'Premium Room', 4, 14000.00, 1, '/images/room-deluxe.jpg'),
(29, 12, '101M', 'Standard Cottage', 2, 8000.00, 1, '/images/room-standard.jpg'),
(30, 12, '102M', 'Executive Suite', 4, 15000.00, 1, '/images/room-suite.jpg'),
(31, 13, '101CO', 'Luxury Suite', 2, 18000.00, 1, '/images/room-deluxe.jpg'),
(32, 13, '102CO', 'Eden Lotus Villa', 4, 35000.00, 1, '/images/room-suite.jpg'),
(33, 14, '101P', 'French Standard Room', 2, 12000.00, 1, '/images/room-standard.jpg'),
(34, 14, '102P', 'Palais Heritage Suite', 4, 22000.00, 1, '/images/room-suite.jpg'),
(35, 15, '101MY', 'Deluxe King Room', 2, 7500.00, 1, '/images/room-deluxe.jpg'),
(36, 15, '102MY', 'Executive Suite', 4, 14000.00, 1, '/images/room-suite.jpg');

-- Insert Sample Bookings
INSERT INTO `Bookings` (`Id`, `UserId`, `RoomId`, `CheckInDate`, `CheckOutDate`, `NumberOfGuests`, `TotalAmount`, `BookingStatus`, `BookingDate`, `ReferenceNumber`) VALUES
(1, 2, 4, DATE_ADD(CURDATE(), INTERVAL 5 DAY), DATE_ADD(CURDATE(), INTERVAL 8 DAY), 2, 30000.00, 'Confirmed', DATE_SUB(NOW(), INTERVAL 5 DAY), 'BK-SEED-01'),
(2, 2, 7, DATE_ADD(CURDATE(), INTERVAL 15 DAY), DATE_ADD(CURDATE(), INTERVAL 17 DAY), 1, 28000.00, 'Confirmed', DATE_SUB(NOW(), INTERVAL 2 DAY), 'BK-SEED-02');

-- Insert Sample Payments
INSERT INTO `Payments` (`Id`, `BookingId`, `Amount`, `PaymentDate`, `TransactionReference`, `Status`) VALUES
(1, 1, 30000.00, DATE_SUB(NOW(), INTERVAL 5 DAY), 'TXN-SEED-01', 'Success'),
(2, 2, 28000.00, DATE_SUB(NOW(), INTERVAL 2 DAY), 'TXN-SEED-02', 'Success');

-- Insert Sample BookingHistory
INSERT INTO `BookingHistory` (`Id`, `BookingId`, `Action`, `ActionDate`, `Details`) VALUES
(1, 1, 'Created', DATE_SUB(NOW(), INTERVAL 5 DAY), 'Seed booking created successfully.'),
(2, 2, 'Created', DATE_SUB(NOW(), INTERVAL 2 DAY), 'Seed booking created successfully.');
