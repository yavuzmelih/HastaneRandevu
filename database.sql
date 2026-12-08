-- HastaneRandevuDB veritabanı kurulum betiği (SQL Server)
-- SQL Server Management Studio'da çalıştırın.

IF DB_ID('HastaneRandevuDB') IS NULL
    CREATE DATABASE HastaneRandevuDB;
GO

USE HastaneRandevuDB;
GO

CREATE TABLE Users (
    UserID      INT IDENTITY(1,1) PRIMARY KEY,
    TcNo        CHAR(11)      NOT NULL UNIQUE,
    FullName    NVARCHAR(100) NOT NULL,
    Password    NVARCHAR(100) NOT NULL,
    Role        NVARCHAR(20)  NOT NULL,   -- 'Hasta', 'Doktor', 'Sekreter'
    BanEndDate  DATE          NULL        -- Randevu cezası bitiş tarihi
);
GO

CREATE TABLE Doctors (
    DoctorID    INT IDENTITY(1,1) PRIMARY KEY,
    UserID      INT           NOT NULL REFERENCES Users(UserID),
    FullName    NVARCHAR(100) NOT NULL,
    Specialty   NVARCHAR(100) NOT NULL
);
GO

CREATE TABLE Appointments (
    AppointmentID   INT IDENTITY(1,1) PRIMARY KEY,
    PatientID       INT          NOT NULL REFERENCES Users(UserID),
    DoctorID        INT          NOT NULL REFERENCES Doctors(DoctorID),
    AppointmentDate DATETIME     NOT NULL,
    Status          NVARCHAR(20) NOT NULL DEFAULT N'Aktif'  -- 'Aktif', 'Tamamlandı', 'Gelmedi', 'İptal Edildi'
);
GO

-- Örnek giriş kullanıcısı (sekreter). Diğer kullanıcılar sekreter ekranından eklenebilir.
INSERT INTO Users (TcNo, FullName, Password, Role)
VALUES ('11111111111', N'Örnek Sekreter', '1234', N'Sekreter');
GO
