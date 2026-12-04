CREATE DATABASE BDPASAJESAEROPUERTO;
GO

USE BDPASAJESAEROPUERTO;
GO

CREATE TABLE Pasajeros (
    id_pasajero INT IDENTITY(1,1) PRIMARY KEY,
    nombres VARCHAR(60) NOT NULL,
    apellidos VARCHAR(60) NOT NULL,
    dni VARCHAR(15) NOT NULL,
    telefono VARCHAR(20) NULL
);
GO

CREATE TABLE Vuelos (
    id_vuelo INT IDENTITY(1,1) PRIMARY KEY,
    ruta VARCHAR(100) NOT NULL,
    aerolinea VARCHAR(60) NOT NULL,
    fecha_salida DATETIME NOT NULL
);
GO

CREATE TABLE Pasajes (
    id_pasaje INT IDENTITY(1,1) PRIMARY KEY,
    id_pasajero INT NOT NULL FOREIGN KEY REFERENCES Pasajeros(id_pasajero),
    id_vuelo INT NOT NULL FOREIGN KEY REFERENCES Vuelos(id_vuelo),
    fecha_compra DATE NOT NULL,
    precio_pagado DECIMAL(10, 2) NOT NULL,
    estado VARCHAR(20) NOT NULL
);
GO