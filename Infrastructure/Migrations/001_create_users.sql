-- 玩家帳號。
-- Username 指定不分大小寫的定序，所以 Roy 和 roy 視為同一個帳號。
-- Balance 不設預設值，起始餘額由後端程式決定。
CREATE TABLE dbo.Users
(
    Id           int IDENTITY(1, 1) NOT NULL,
    Username     varchar(20) COLLATE Latin1_General_100_CI_AS NOT NULL,
    PasswordHash nvarchar(256) NOT NULL,
    Balance      int NOT NULL,
    CreatedAt    datetime2 NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT SYSUTCDATETIME(),

    CONSTRAINT PK_Users PRIMARY KEY (Id),
    CONSTRAINT UQ_Users_Username UNIQUE (Username),
    CONSTRAINT CK_Users_Balance_NotNegative CHECK (Balance >= 0)
);
