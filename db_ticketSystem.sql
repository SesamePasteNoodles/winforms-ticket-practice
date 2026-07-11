-- 1. 建立資料庫
--CREATE DATABASE [石阮售票系統];
--GO

USE [石阮售票系統];
GO

-- 2. 修改後的 Users 表
CREATE TABLE [Users] (
    [id] INT PRIMARY KEY IDENTITY(1,1),
    [account] VARCHAR(50) UNIQUE NOT NULL,
    [password] VARCHAR(255) NOT NULL, -- 擴展長度以利雜湊儲存
    [email] VARCHAR(50) UNIQUE NOT NULL CHECK ([email] LIKE '%@%'), -- CHECK 約束過濾 Email 格式
    [full_name] NVARCHAR(50) NOT NULL,
    [birthday] DATE NOT NULL, -- social_id 改為生日
    [cellphone] VARCHAR(20) UNIQUE NOT NULL,
    [is_blacklist] BIT NOT NULL DEFAULT 0, -- 預設0, 封鎖1
    [is_admin] BIT NOT NULL DEFAULT 0, -- 預設0, 管理員1
    [created_at] DATETIME NOT NULL DEFAULT GETDATE()
);

-- 3. 建立 Artists 表
CREATE TABLE [Artists] (
    [id] INT PRIMARY KEY IDENTITY(1,1),
    [name] NVARCHAR(50) UNIQUE NOT NULL
);

-- 4. 建立 Fields 表
CREATE TABLE [Fields] (
    [id] INT PRIMARY KEY IDENTITY(1,1),
    [name] NVARCHAR(50) UNIQUE NOT NULL,
    [city] NVARCHAR(10) NOT NULL,
    [address] NVARCHAR(50) NOT NULL, -- 【已修改】移除 UNIQUE 限制，允許多個場館位於同一地址
    [capacity] INT NOT NULL
);

-- 5. 建立 Events 表
CREATE TABLE [Events] (
    [id] INT PRIMARY KEY IDENTITY(1,1),
    [title] NVARCHAR(50) NOT NULL,
    [artist_id] INT NOT NULL,
    [fields_id] INT NOT NULL,
    [sales_start_at] DATETIME NULL, -- 售票開始時間
    [sales_end_at] DATETIME NULL,   -- 售票結束時間
    [status] TINYINT DEFAULT 0,     -- 活動狀態
                                    --0: 審核中/草稿。
                                    --1: 已發佈（前台看得到，但可能還沒開賣）。
                                    --2: 售票中。
                                    --3: 已售罄。
                                    --4: 已結束（或已下架）。
    [description] NVARCHAR(MAX),   -- 活動介紹 (順便補充)
    [image_cover] varchar(1000), -- 封面圖
    [image_field] varchar(1000), -- 場地圖
    CONSTRAINT FK_Events_Artists FOREIGN KEY ([artist_id]) REFERENCES [Artists]([id]),
    CONSTRAINT FK_Events_Fields FOREIGN KEY ([fields_id]) REFERENCES [Fields]([id])
);

-- 6. 建立 Sessions 表
CREATE TABLE [Sessions] (
    [id] INT PRIMARY KEY IDENTITY(1,1),
    [events_id] INT NOT NULL,
    [datetime] DATETIME NOT NULL,
    CONSTRAINT FK_Sessions_Events FOREIGN KEY ([events_id]) REFERENCES [Events]([id])
);

-- 7. 建立 Seat_Categories 表
CREATE TABLE [SeatCategories] (
    [id] INT PRIMARY KEY IDENTITY(1,1),
    [name] NVARCHAR(50) UNIQUE NOT NULL
);

-- 8. 建立 Session_Prices 表
CREATE TABLE [Sessions_Price] (
    [id] INT PRIMARY KEY IDENTITY(1,1),
    [sessions_id] INT NOT NULL,
    [seatcategories_id] INT NOT NULL,
    [price] INT NOT NULL,
    CONSTRAINT FK_Prices_Sessions FOREIGN KEY ([sessions_id]) REFERENCES [Sessions]([id]),
    CONSTRAINT FK_Prices_Categories FOREIGN KEY ([seatcategories_id]) REFERENCES [SeatCategories]([id]),
    CONSTRAINT UQ_Session_Category UNIQUE ([sessions_id], [seatcategories_id])
);

-- 9. 修改後的 Seats 表
CREATE TABLE [Seats] (
    [id] INT PRIMARY KEY IDENTITY(1,1),
    [fields_id] INT NOT NULL,
    [categories_id] INT NOT NULL,
    [row_number] NVARCHAR(10) NOT NULL,
    [seat_number] INT NOT NULL,
    CONSTRAINT FK_Seats_Fields FOREIGN KEY ([fields_id]) REFERENCES [Fields]([id]),
    CONSTRAINT FK_Seats_Categories FOREIGN KEY ([categories_id]) REFERENCES [SeatCategories]([id]),
    INDEX IX_Seats_FieldsID ([fields_id])-- 在 fields_id 上建立索引 (加快場地座位查詢)
);

-- 10. 建立 Session_Seats 表
CREATE TABLE [Session_Seats] (
    [id] INT PRIMARY KEY IDENTITY(1,1),
    [sessions_id] INT NOT NULL,
    [seats_id] INT NOT NULL,
    [status] INT NOT NULL DEFAULT 0,
    CONSTRAINT FK_SessionSeats_Sessions FOREIGN KEY ([sessions_id]) REFERENCES [Sessions]([id]),
    CONSTRAINT FK_SessionSeats_Seats FOREIGN KEY ([seats_id]) REFERENCES [Seats]([id]),
    CONSTRAINT UQ_Session_Seat UNIQUE ([sessions_id], [seats_id])
);

-- 11. 建立 Orders 表
CREATE TABLE [Orders] (
    [id] INT PRIMARY KEY IDENTITY(1,1),
    [users_id] INT NOT NULL,
    [sessions_id] INT NOT NULL,
    [order_time] DATETIME NOT NULL DEFAULT GETDATE(),
    [amount] INT NOT NULL,
    [total_price] INT NOT NULL,
    [status] INT NOT NULL, --0: 待付款, 1: 已付款, 2: 已取消, 3: 退款中, 4: 已退款
    CONSTRAINT FK_Orders_Users FOREIGN KEY ([users_id]) REFERENCES [Users]([id]),
    CONSTRAINT FK_Orders_Sessions FOREIGN KEY ([sessions_id]) REFERENCES [Sessions]([id]),
    INDEX IX_Orders_UsersID ([users_id])
);

-- 12. 修改後的 Tickets 表
CREATE TABLE [Tickets] (
    [id] INT PRIMARY KEY IDENTITY(1,1),
    [orders_id] INT NOT NULL,
    [sessions_id] INT NOT NULL,
    [seats_id] INT NOT NULL,
        -- 核心：改用 UNIQUEIDENTIFIER 儲存 UUID
    -- NEWID() 會在插入資料時自動生成一個隨機的 UUID
    [qr_token] UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID() UNIQUE,    
    [is_used] BIT NOT NULL DEFAULT 0,
    [used_at] DATETIME NULL,    
    -- 快照資訊
    [purchased_price] INT NOT NULL,
    [seat_category_snapshot] NVARCHAR(50) NOT NULL,
    CONSTRAINT FK_Tickets_Orders FOREIGN KEY ([orders_id]) REFERENCES [Orders]([id]),
    CONSTRAINT FK_Tickets_Sessions FOREIGN KEY ([sessions_id]) REFERENCES [Sessions]([id]),
    CONSTRAINT FK_Tickets_Seats FOREIGN KEY ([seats_id]) REFERENCES [Seats]([id])
);
GO