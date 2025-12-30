CREATE DATABASE GymManagerDB;
GO

USE GymManagerDB;
GO

CREATE TABLE Socios (
    IdSocio INT PRIMARY KEY IDENTITY(1,1),
    Nombre VARCHAR(50) NOT NULL,
    Apellido VARCHAR(50) NOT NULL,
    DNI VARCHAR(20) UNIQUE NOT NULL,
    Telefono VARCHAR(20) NULL,
    FechaRegistro DATETIME DEFAULT GETDATE(),
    Activo BIT DEFAULT 1
);
GO

CREATE TABLE Pagos (
    IdPago INT PRIMARY KEY IDENTITY(1,1),
    IdSocio INT NOT NULL,
    FechaPago DATETIME DEFAULT GETDATE(),
    Monto DECIMAL(10, 2) NOT NULL,
    FechaVencimiento DATE NOT NULL,
    CONSTRAINT FK_Pagos_Socios FOREIGN KEY (IdSocio) REFERENCES Socios(IdSocio)
);
GO

-- Datos de prueba iniciales
INSERT INTO Socios (Nombre, Apellido, DNI, Telefono)
VALUES ('Usuario', 'Prueba', '12345678', '000-0000');
