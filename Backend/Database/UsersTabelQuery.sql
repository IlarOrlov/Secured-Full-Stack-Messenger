CREATE TABLE Users (
    id             INT IDENTITY(1,1) PRIMARY KEY,
    name           NVARCHAR(255) NOT NULL,
    email          NVARCHAR(255) UNIQUE NOT NULL,
    password_hash  NVARCHAR(255) NOT NULL, -- Hashed & salted
    profile_picture VARBINARY(MAX), -- Binary image data
    created_at     DATETIME DEFAULT GETDATE()
);