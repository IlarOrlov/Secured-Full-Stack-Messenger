CREATE TABLE Contacts (
    id             INT IDENTITY(1,1) PRIMARY KEY,
    user_id        INT NOT NULL,
    contact_id     INT NOT NULL,
    is_blocked     BIT DEFAULT 0,
    created_at     DATETIME DEFAULT GETDATE(),
    CONSTRAINT FK_Contacts_User FOREIGN KEY (user_id) REFERENCES Users(id) ON DELETE CASCADE,
    CONSTRAINT FK_Contacts_Contact FOREIGN KEY (contact_id) REFERENCES Users(id) ON DELETE NO ACTION,
    CONSTRAINT UQ_Contacts UNIQUE (user_id, contact_id) -- Prevents duplicate contacts
);