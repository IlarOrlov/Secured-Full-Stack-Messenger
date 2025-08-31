CREATE TABLE Chats (
    id             INT IDENTITY(1,1) PRIMARY KEY,
    is_group       BIT DEFAULT 0,
    created_at     DATETIME DEFAULT GETDATE()
);