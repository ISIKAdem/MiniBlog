-- =====================================================
-- MiniBlog / Duyuru Sistemi - Veritabanı Scripti
-- SQL Server Express | Database First (Code First KULLANILMADI)
-- Önce bu script çalıştırılır, sonra modeller
-- Scaffold-DbContext komutuyla veritabanından üretilir.
-- =====================================================

SET NOCOUNT ON;
GO

IF DB_ID('MiniBlogDb') IS NULL
    CREATE DATABASE MiniBlogDb;
GO

USE MiniBlogDb;
GO

-- Script tekrar çalıştırılırsa tabloları temizle (bağımlı tablolar önce silinir)
DROP TABLE IF EXISTS Comments, Posts, Categories, Users;
GO

-- 1) Kullanıcılar (rol bilgisi burada tutulur: Admin / Uye)
CREATE TABLE Users (
    Id            INT IDENTITY(1,1) PRIMARY KEY,
    FullName      NVARCHAR(100) NOT NULL,
    Email         NVARCHAR(150) NOT NULL,
    PasswordHash  VARCHAR(64)   NOT NULL,   -- SHA-256 özeti (hex)
    Role          VARCHAR(10)   NOT NULL CONSTRAINT DF_Users_Role DEFAULT 'Uye',
    CreatedAt     DATETIME2     NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT GETDATE(),
    CONSTRAINT UQ_Users_Email UNIQUE (Email),
    CONSTRAINT CK_Users_Role CHECK (Role IN ('Admin', 'Uye'))
);
GO

-- 2) Kategoriler
CREATE TABLE Categories (
    Id    INT IDENTITY(1,1) PRIMARY KEY,
    Name  NVARCHAR(50) NOT NULL,
    CONSTRAINT UQ_Categories_Name UNIQUE (Name)
);
GO

-- 3) Yazılar (her yazının bir kategorisi ve bir yazarı vardır)
CREATE TABLE Posts (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    Title       NVARCHAR(200) NOT NULL,
    Content     NVARCHAR(MAX) NOT NULL,
    CategoryId  INT NOT NULL,
    UserId      INT NOT NULL,
    CreatedAt   DATETIME2 NOT NULL CONSTRAINT DF_Posts_CreatedAt DEFAULT GETDATE(),
    CONSTRAINT FK_Posts_Categories FOREIGN KEY (CategoryId) REFERENCES Categories(Id),
    CONSTRAINT FK_Posts_Users      FOREIGN KEY (UserId)     REFERENCES Users(Id)
);
GO

-- 4) Yorumlar (yazı silinince yorumları da otomatik silinir)
CREATE TABLE Comments (
    Id         INT IDENTITY(1,1) PRIMARY KEY,
    Content    NVARCHAR(1000) NOT NULL,
    PostId     INT NOT NULL,
    UserId     INT NOT NULL,
    CreatedAt  DATETIME2 NOT NULL CONSTRAINT DF_Comments_CreatedAt DEFAULT GETDATE(),
    CONSTRAINT FK_Comments_Posts FOREIGN KEY (PostId) REFERENCES Posts(Id) ON DELETE CASCADE,
    CONSTRAINT FK_Comments_Users FOREIGN KEY (UserId) REFERENCES Users(Id)
);
GO

-- =====================================================
-- Örnek veriler
-- Admin girişi : admin@blog.com / Admin123!
-- Üye girişi   : uye@blog.com   / Uye123!
-- =====================================================

INSERT INTO Users (FullName, Email, PasswordHash, Role) VALUES
(N'Site Yöneticisi', 'admin@blog.com', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'Admin123!'), 2), 'Admin'),
(N'Deneme Üye',      'uye@blog.com',   CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'Uye123!'),   2), 'Uye');

INSERT INTO Categories (Name) VALUES
(N'Duyurular'), (N'Teknoloji'), (N'Etkinlikler');

INSERT INTO Posts (Title, Content, CategoryId, UserId, CreatedAt) VALUES
(N'Blogumuz yayında!',
 N'MiniBlog sistemimize hoş geldiniz. Buradan duyuruları takip edebilir, üye olarak yazılara yorum yapabilirsiniz.',
 1, 1, DATEADD(DAY, -10, GETDATE())),
(N'ASP.NET Core MVC nedir?',
 N'ASP.NET Core MVC; uygulamayı Model, View ve Controller katmanlarına ayıran, Microsoft tarafından geliştirilen açık kaynaklı bir web framework''üdür. Model veriyi, View arayüzü, Controller ise istekleri yöneten katmandır.',
 2, 1, DATEADD(DAY, -8, GETDATE())),
(N'Bahar şenliği programı',
 N'Bahar şenliği etkinlik programı yakında bu sayfada paylaşılacaktır. Konserler, söyleşiler ve atölyeler için takipte kalın.',
 3, 1, DATEADD(DAY, -6, GETDATE())),
(N'Entity Framework ile Database First',
 N'Database First yaklaşımında önce veritabanı tasarlanır, ardından Entity Framework Core''un Scaffold-DbContext komutuyla model sınıfları veritabanından otomatik üretilir.',
 2, 1, DATEADD(DAY, -4, GETDATE())),
(N'Kütüphane çalışma saatleri güncellendi',
 N'Final dönemi boyunca kütüphane hafta içi 08.00 - 23.00, hafta sonu 09.00 - 20.00 saatleri arasında açık olacaktır.',
 1, 1, DATEADD(DAY, -2, GETDATE())),
(N'Yazılım kariyer günleri',
 N'Sektörden konuşmacıların katılacağı yazılım kariyer günleri etkinliğine tüm öğrenciler davetlidir. Kayıt için duyuruları takip edin.',
 3, 1, DATEADD(HOUR, -5, GETDATE()));

INSERT INTO Comments (Content, PostId, UserId, CreatedAt) VALUES
(N'Hayırlı olsun, çok güzel olmuş!', 1, 2, DATEADD(DAY, -9, GETDATE())),
(N'Açıklayıcı bir yazı, teşekkürler.', 2, 2, DATEADD(DAY, -7, GETDATE())),
(N'Kayıt tarihi belli oldu mu?', 6, 2, DATEADD(HOUR, -2, GETDATE()));
GO

-- Kontrol
SELECT Id, FullName, Email, Role FROM Users;
SELECT Id, Name FROM Categories;
SELECT Id, Title, CategoryId, UserId FROM Posts;
SELECT Id, PostId, UserId, Content FROM Comments;
GO
