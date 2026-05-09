CREATE DATABASE EventManagementDb;
GO
USE EventManagementDb;
GO

-- Drop existing tables to avoid conflicts and recreate the schema cleanly
DROP TABLE IF EXISTS tickets;
DROP TABLE IF EXISTS bookings;
DROP TABLE IF EXISTS ticket_types;
DROP TABLE IF EXISTS events;
DROP TABLE IF EXISTS categories;
DROP TABLE IF EXISTS users;

-- 1. Bảng Người dùng
CREATE TABLE users (
    id INT PRIMARY KEY IDENTITY(1,1),
    full_name NVARCHAR(100) NOT NULL,
    email VARCHAR(100) UNIQUE NOT NULL,
    password_hash VARCHAR(255) NOT NULL,
    phone VARCHAR(20),
    role VARCHAR(20) CHECK (role IN ('admin', 'organizer', 'attendee')) DEFAULT 'attendee',
    created_at DATETIME DEFAULT GETDATE(),
    avatar_url VARCHAR(255) NULL,
    is_active BIT DEFAULT 1,
    updated_at DATETIME DEFAULT GETDATE(),
    is_deleted BIT DEFAULT 0
);

-- 2. Bảng Danh mục sự kiện
CREATE TABLE categories (
    id INT PRIMARY KEY IDENTITY(1,1),
    name NVARCHAR(50) NOT NULL,
    description NVARCHAR(MAX)
);

-- 3. Bảng Sự kiện
CREATE TABLE events (
    id INT PRIMARY KEY IDENTITY(1,1),
    organizer_id INT NOT NULL,
    category_id INT NOT NULL,
    title NVARCHAR(255) NOT NULL,
    description NVARCHAR(MAX),
    start_time DATETIME NOT NULL,
    end_time DATETIME NOT NULL,
    banner_url VARCHAR(255),
    status VARCHAR(20) CHECK (status IN ('draft', 'published', 'cancelled', 'completed')) DEFAULT 'draft',
    created_at DATETIME DEFAULT GETDATE(),
    updated_at DATETIME DEFAULT GETDATE(),
    venue_id INT NULL,
    is_deleted BIT DEFAULT 0,
    FOREIGN KEY (organizer_id) REFERENCES users(id),
    FOREIGN KEY (category_id) REFERENCES categories(id)
);

-- 4. Bảng Hạng vé
CREATE TABLE ticket_types (
    id INT PRIMARY KEY IDENTITY(1,1),
    event_id INT NOT NULL,
    name NVARCHAR(50) NOT NULL, 
    price DECIMAL(10, 2) DEFAULT 0.00,
    quantity INT NOT NULL, 
    sold INT DEFAULT 0,    
    FOREIGN KEY (event_id) REFERENCES events(id) ON DELETE CASCADE
);

-- 5. Bảng Đơn đặt vé (Giao dịch)
CREATE TABLE bookings (
    id INT PRIMARY KEY IDENTITY(1,1),
    user_id INT NOT NULL,
    event_id INT NOT NULL,
    total_amount DECIMAL(10, 2) NOT NULL,
    status VARCHAR(20) CHECK (status IN ('pending', 'paid', 'cancelled')) DEFAULT 'pending',
    created_at DATETIME DEFAULT GETDATE(),
    updated_at DATETIME DEFAULT GETDATE(),
    is_deleted BIT DEFAULT 0,
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (event_id) REFERENCES events(id)
    -- Optionally, you can add ON DELETE CASCADE here as well if you want bookings to delete when an event is deleted.
);

-- 6. Bảng Chi tiết vé (Dùng để Check-in)
CREATE TABLE tickets (
    id INT PRIMARY KEY IDENTITY(1,1),
    booking_id INT NOT NULL,
    ticket_type_id INT NOT NULL,
    qr_code VARCHAR(100) UNIQUE NOT NULL, 
    is_checked_in BIT DEFAULT 0,
    check_in_time DATETIME NULL,
    updated_at DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (booking_id) REFERENCES bookings(id) ON DELETE CASCADE,
    FOREIGN KEY (ticket_type_id) REFERENCES ticket_types(id)
);

-- 7. Bảng Địa điểm (Venues)
CREATE TABLE venues (
    id INT PRIMARY KEY IDENTITY(1,1),
    name NVARCHAR(255) NOT NULL,
    address NVARCHAR(MAX) NOT NULL,
    capacity INT NULL,
    latitude DECIMAL(10, 8) NULL,
    longitude DECIMAL(11, 8) NULL,
    created_at DATETIME DEFAULT GETDATE()
);

-- 8. Bảng Hình ảnh / Media Sự kiện (Thư viện ảnh/video)
CREATE TABLE event_media (
    id INT PRIMARY KEY IDENTITY(1,1),
    event_id INT NOT NULL,
    media_url VARCHAR(255) NOT NULL,
    media_type VARCHAR(50) CHECK (media_type IN ('image', 'video')) DEFAULT 'image',
    is_primary BIT DEFAULT 0,
    created_at DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (event_id) REFERENCES events(id) ON DELETE CASCADE
);

-- 9. Bảng Đánh giá & Bình luận (Reviews)
CREATE TABLE reviews (
    id INT PRIMARY KEY IDENTITY(1,1),
    event_id INT NOT NULL,
    user_id INT NOT NULL,
    rating INT CHECK (rating >= 1 AND rating <= 5) NOT NULL,
    comment NVARCHAR(MAX) NULL,
    created_at DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (event_id) REFERENCES events(id) ON DELETE CASCADE,
    FOREIGN KEY (user_id) REFERENCES users(id)
);