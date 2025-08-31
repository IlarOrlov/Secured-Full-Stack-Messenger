CREATE TABLE ChatParticipants (
    id        INT IDENTITY(1,1) PRIMARY KEY,
    chat_id   INT NOT NULL,
    user_id   INT NOT NULL,
    CONSTRAINT FK_ChatParticipants_Chat FOREIGN KEY (chat_id) REFERENCES Chats(id) ON DELETE CASCADE,
    CONSTRAINT FK_ChatParticipants_User FOREIGN KEY (user_id) REFERENCES Users(id) ON DELETE CASCADE,
    CONSTRAINT UQ_ChatParticipants UNIQUE (chat_id, user_id) -- Prevents duplicate chat participants
);

CREATE TABLE Messages (
    id             INT IDENTITY(1,1) PRIMARY KEY,
    chat_id        INT NOT NULL,
    sender_id      INT NOT NULL,
    file_path      NVARCHAR(500) NOT NULL, -- Path to encrypted message file
    is_delivered   BIT DEFAULT 0,
    is_read        BIT DEFAULT 0,
    sent_at        DATETIME DEFAULT GETDATE(),
    CONSTRAINT FK_Messages_Chat FOREIGN KEY (chat_id) REFERENCES Chats(id) ON DELETE CASCADE,
    CONSTRAINT FK_Messages_Sender FOREIGN KEY (sender_id) REFERENCES Users(id) ON DELETE CASCADE
);