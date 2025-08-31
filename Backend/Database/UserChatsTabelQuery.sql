CREATE TABLE UserChats (
    chat_id        INT NOT NULL,
    user_id        INT NOT NULL,
    PRIMARY KEY (chat_id, user_id),
    CONSTRAINT FK_UserChats_Chat FOREIGN KEY (chat_id) REFERENCES Chats(id) ON DELETE CASCADE,
    CONSTRAINT FK_UserChats_User FOREIGN KEY (user_id) REFERENCES Users(id) ON DELETE CASCADE
);