CREATE TABLE stations (
    station_id INT PRIMARY KEY IDENTITY(1,1),
    [name] NVARCHAR(100) NOT NULL,
    latitude DECIMAL(9,6) NOT NULL,
    longitude DECIMAL(9,6) NOT NULL,
    altitude DECIMAL(6,2) NOT NULL,
    installation_date DATE NOT NULL,
    [description] NVARCHAR(MAX),
);

CREATE TABLE instruments (
    instrument_id INT PRIMARY KEY IDENTITY(1,1),
    station_id INT NOT NULL,
    type NVARCHAR(50) NOT NULL CHECK (type IN (
        'thermometer', 'barometer', 'hygrometer', 'anemometer', 'pluviometer')),
    model NVARCHAR(50),
    serial_number NVARCHAR(50),
    installation_date DATE,
    last_calibration DATE,
    next_calibration DATE,
    [status] NVARCHAR(20) DEFAULT 'active' CHECK (status IN ('active', 'maintenance', 'out_of_service')),
    FOREIGN KEY (station_id) REFERENCES stations(station_id)
);

CREATE TABLE temperature_measurements (
    measurement_id INT PRIMARY KEY IDENTITY(1,1),
    instrument_id INT NOT NULL,
    measurement_time DATETIME2 NOT NULL,
    air_temperature DECIMAL(5,2),
    soil_temperature DECIMAL(5,2),
    soil_depth DECIMAL(5,2),
    is_max BIT DEFAULT 0,
    is_min BIT DEFAULT 0,
    FOREIGN KEY (instrument_id) REFERENCES instruments(instrument_id)
);

CREATE TABLE pressure_measurements (
    measurement_id INT PRIMARY KEY IDENTITY(1,1),
    instrument_id INT NOT NULL,
    measurement_time DATETIME2 NOT NULL,
    pressure DECIMAL(7,2),
    pressure_tendency NVARCHAR(10) CHECK (pressure_tendency IN ('rising', 'falling', 'steady', NULL)),
    FOREIGN KEY (instrument_id) REFERENCES instruments(instrument_id)
);

CREATE TABLE humidity_measurements (
    measurement_id INT PRIMARY KEY IDENTITY(1,1),
    instrument_id INT NOT NULL,
    measurement_time DATETIME2 NOT NULL,
    humidity DECIMAL(5,2),
    dew_point DECIMAL(5,2),
    FOREIGN KEY (instrument_id) REFERENCES instruments(instrument_id)
);

CREATE TABLE wind_measurements (
    measurement_id INT PRIMARY KEY IDENTITY(1,1),
    instrument_id INT NOT NULL,
    measurement_time DATETIME2 NOT NULL,
    wind_speed DECIMAL(5,2),
    wind_direction INT,
    gust_speed DECIMAL(5,2),
    FOREIGN KEY (instrument_id) REFERENCES instruments(instrument_id)
);

CREATE TABLE precipitation_measurements (
    measurement_id INT PRIMARY KEY IDENTITY(1,1),
    instrument_id INT NOT NULL,
    measurement_time DATETIME2 NOT NULL,
    amount DECIMAL(6,2),
    duration INT,
    [type] NVARCHAR(10) NOT NULL CHECK (type IN ('rain', 'snow', 'hail', 'sleet', 'none')),
    snow_depth DECIMAL(6,2),
    water_equivalent DECIMAL(6,2),
    FOREIGN KEY (instrument_id) REFERENCES instruments(instrument_id)
);

CREATE TABLE special_phenomena (
    phenomenon_id INT PRIMARY KEY IDENTITY(1,1),
    station_id INT NOT NULL,
    observation_time DATETIME2 NOT NULL,
    phenomenon_type NVARCHAR(20) NOT NULL CHECK (phenomenon_type IN (
        'ice_deposit', 'frost', 'fog', 'thunderstorm', 'hail', 
        'solar_radiation', 'evaporation', 'visibility', 'cloud_base')),
    intensity DECIMAL(6,2),
    duration INT,
    thickness DECIMAL(5,2),
    visibility DECIMAL(6,2),
    cloud_base INT,
    solar_hours DECIMAL(4,2),
    evaporation_amount DECIMAL(6,2),
    FOREIGN KEY (station_id) REFERENCES stations(station_id)
);



CREATE TABLE Users (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(128) NOT NULL,
    FullName NVARCHAR(100),
    Email NVARCHAR(100),
	[Permissions] INT NOT NULL,
	LastEditDate DATETIME DEFAULT GETDATE(),
    CreatedDate DATETIME DEFAULT GETDATE()
);
DELETE FROM [dbo].[Users]

/*SELECT *

DROP TABLE special_phenomena
DROP TABLE [dbo].[humidity_measurements]
DROP TABLE [dbo].[instruments]
DROP TABLE [dbo].[precipitation_measurements]
DROP TABLE [dbo].[pressure_measurements]
DROP TABLE [dbo].[stations]
DROP TABLE [dbo].[temperature_measurements]
DROP TABLE [dbo].[Users]
DROP TABLE [dbo].[wind_measurements]
*/
DELETE FROM [dbo].[instruments]
DELETE FROM [dbo].[stations]
DBCC CHECKIDENT ('[stations]', RESEED, 0);
DBCC CHECKIDENT ('[instruments]', RESEED, 0);
DELETE FROM [dbo].[precipitation_measurements]

DELETE FROM [dbo].[humidity_measurements]
DBCC CHECKIDENT ('[humidity_measurements]', RESEED, 0);
DELETE FROM [dbo].[precipitation_measurements]
DBCC CHECKIDENT ('[precipitation_measurements]', RESEED, 0);
DELETE FROM [dbo].[pressure_measurements]
DBCC CHECKIDENT ('[pressure_measurements]', RESEED, 0);
DELETE FROM [dbo].[temperature_measurements]
DBCC CHECKIDENT ('[temperature_measurements]', RESEED, 0);
DELETE FROM [dbo].[wind_measurements]
DBCC CHECKIDENT ('[wind_measurements]', RESEED, 0);

DELETE FROM [dbo].[special_phenomena]
DBCC CHECKIDENT ('[special_phenomena]', RESEED, 0);


CREATE TRIGGER ProtectAdminUserTrigger
ON Users
FOR DELETE, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @AdminPermission INT = 63;
    DECLARE @OtherAdminsCount INT;
    IF EXISTS (SELECT 1 FROM deleted) AND NOT EXISTS (SELECT 1 FROM inserted)
    BEGIN
        IF EXISTS (SELECT 1 FROM deleted WHERE Permissions = @AdminPermission)
        BEGIN
            SELECT @OtherAdminsCount = COUNT(*) 
            FROM Users 
            WHERE Permissions = @AdminPermission;
            IF @OtherAdminsCount = 0
            BEGIN
                ROLLBACK TRANSACTION;
                RAISERROR('Ќе удаетс€ удалить последнего пользовател€ с правами доступа Admin. ƒолжен остатьс€ хот€ бы один пользователь с правами администратора.', 16, 1);
                RETURN;
            END
        END
    END
    IF EXISTS (SELECT 1 FROM inserted) AND EXISTS (SELECT 1 FROM deleted)
    BEGIN
        IF EXISTS (
            SELECT 1 
            FROM inserted i
            JOIN deleted d ON i.Id = d.Id
            WHERE d.Permissions = @AdminPermission AND i.Permissions <> @AdminPermission
        )
        BEGIN
            SELECT @OtherAdminsCount = COUNT(*) 
            FROM Users 
            WHERE Permissions = @AdminPermission
            AND Id NOT IN (SELECT Id FROM deleted WHERE Permissions = @AdminPermission);
            IF @OtherAdminsCount = 0
            BEGIN
                ROLLBACK TRANSACTION;
                RAISERROR('Ќе удаетс€ изменить права доступа дл€ последнего пользовател€ с правами доступа Admin. ƒолжен остатьс€ хот€ бы один пользователь с правами администратора.', 16, 1);
                RETURN;
            END
        END
    END
END;

/*
CREATE TRIGGER ProtectAdminUserTrigger
ON Users
INSTEAD OF DELETE, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @AdminPermission INT = 63;
    DECLARE @OtherAdminsCount INT;
    IF EXISTS (SELECT 1 FROM deleted)
    AND NOT EXISTS (SELECT 1 FROM inserted)
    BEGIN
        IF EXISTS (SELECT 1 FROM deleted WHERE Permissions = @AdminPermission)
        BEGIN
            SELECT @OtherAdminsCount = COUNT(*) 
            FROM Users 
            WHERE Permissions = @AdminPermission
            AND Id NOT IN (SELECT Id FROM deleted);
            IF @OtherAdminsCount = 0
            BEGIN
                RAISERROR('Ќе удаетс€ удалить последнего пользовател€ с правами доступа Admin. ƒолжен остатьс€ хот€ бы один пользователь с правами администратора.', 16, 1);
                RETURN;
            END
        END
        DELETE FROM Users WHERE Id IN (SELECT Id FROM deleted);
    END
    IF EXISTS (SELECT 1 FROM inserted) AND EXISTS (SELECT 1 FROM deleted)
    BEGIN
        IF EXISTS (
            SELECT 1 
            FROM inserted i
            JOIN deleted d ON i.Id = d.Id
            WHERE d.Permissions = @AdminPermission AND i.Permissions <> @AdminPermission
        )
        BEGIN
            SELECT @OtherAdminsCount = COUNT(*) 
            FROM Users 
            WHERE Permissions = @AdminPermission
            AND Id NOT IN (SELECT Id FROM deleted);
            IF @OtherAdminsCount = 0
            BEGIN
                RAISERROR('Ќе удаетс€ изменить права доступа дл€ последнего пользовател€ с правами доступа Admin. ƒолжен остатьс€ хот€ бы один пользователь с правами администратора.', 16, 1);
                RETURN;
            END
        END
        UPDATE u
        SET 
            Username = i.Username,
            PasswordHash = i.PasswordHash,
            FullName = i.FullName,
            Email = i.Email,
            Permissions = i.Permissions,
            LastEditDate = GETDATE()
        FROM Users u
        INNER JOIN inserted i ON u.Id = i.Id;
    END
END;
*/