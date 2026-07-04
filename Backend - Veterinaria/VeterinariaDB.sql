CREATE DATABASE VeterinariaDB;

USE VeterinariaDB;

CREATE TABLE Rol(
    IdRol INT IDENTITY(1,1) PRIMARY KEY,
    NombreRol VARCHAR(30) NOT NULL UNIQUE
);

CREATE TABLE Persona(
    DocPersona INT PRIMARY KEY,
    TipoDoc VARCHAR(20) NOT NULL,
    PrimerNombre VARCHAR(50) NOT NULL,
    SegundoNombre VARCHAR(50),
    PrimerApellido VARCHAR(50) NOT NULL,
    SegundoApellido VARCHAR(50),
    Email VARCHAR(100) UNIQUE NOT NULL,
    Telefono VARCHAR(15)
);

CREATE TABLE Usuario(
    IdUsuario INT IDENTITY(1,1) PRIMARY KEY,
    UserName VARCHAR(50) NOT NULL UNIQUE,
    PasswordHash VARCHAR(255) NOT NULL,
    Persona_DocPersona INT NOT NULL UNIQUE,

    FOREIGN KEY(Persona_DocPersona)
    REFERENCES Persona(DocPersona)
);

CREATE TABLE Persona_Rol(
    Persona_DocPersona INT,
    Rol_IdRol INT,
    PRIMARY KEY(Persona_DocPersona, Rol_IdRol),

    FOREIGN KEY(Persona_DocPersona)
    REFERENCES Persona(DocPersona),

    FOREIGN KEY(Rol_IdRol)
    REFERENCES Rol(IdRol)
);


CREATE TABLE Veterinario(
    IdVeterinario INT IDENTITY(1,1) PRIMARY KEY,
    Persona_DocPersona INT NOT NULL UNIQUE,
    Especialidad VARCHAR(100),

    FOREIGN KEY(Persona_DocPersona)
    REFERENCES Persona(DocPersona)
);

CREATE TABLE Servicio(
    IdServicio INT IDENTITY(1,1) PRIMARY KEY,
    NombreServicio VARCHAR(50) NOT NULL,
    Precio DECIMAL(10,2),
    DuracionMinutos INT
);

CREATE TABLE Estado_Cita(
    IdEstado INT IDENTITY(1,1) PRIMARY KEY,
    NombreEstado VARCHAR(30) NOT NULL UNIQUE
);

CREATE TABLE Mascota(
    IdMascota INT IDENTITY(1,1) PRIMARY KEY,
    NombreMascota VARCHAR(50) NOT NULL,
    Especie VARCHAR(30) NOT NULL,
    Raza VARCHAR(50),
    Sexo VARCHAR(10),
    FechaNacimiento DATE,
    Dueno INT NOT NULL,

    FOREIGN KEY(Dueno)
    REFERENCES Persona(DocPersona)
);

CREATE TABLE Cita(
    IdCita INT IDENTITY(1,1) PRIMARY KEY,
    Fecha_Hora DATETIME NOT NULL,
    Mascota INT NOT NULL,
    Veterinario INT NOT NULL,
    Servicio INT NOT NULL,
    Estado INT NOT NULL,
    Observaciones VARCHAR(300),
    FechaCreacion DATETIME DEFAULT GETDATE(),

    FOREIGN KEY(Mascota)
    REFERENCES Mascota(IdMascota),

    FOREIGN KEY(Veterinario)
    REFERENCES Veterinario(IdVeterinario),

    FOREIGN KEY(Servicio)
    REFERENCES Servicio(IdServicio),

    FOREIGN KEY(Estado)
    REFERENCES Estado_Cita(IdEstado)
);

CREATE TABLE Historia_Clinica(
    IdHistoriaClinica INT IDENTITY(1,1) PRIMARY KEY,
    Mascota INT NOT NULL UNIQUE,

    FOREIGN KEY(Mascota)
    REFERENCES Mascota(IdMascota)
);

CREATE TABLE Detalle_Historia_Clinica(
    IdDetalle INT IDENTITY(1,1) PRIMARY KEY,
    Fecha DATETIME NOT NULL DEFAULT GETDATE(),
    Diagnostico VARCHAR(500),
    Tratamiento VARCHAR(1000),
    Observaciones VARCHAR(1000),
    HistoriaClinica INT NOT NULL,
    Veterinario INT NOT NULL,
    Cita INT,

    FOREIGN KEY(HistoriaClinica)
    REFERENCES Historia_Clinica(IdHistoriaClinica),

    FOREIGN KEY(Veterinario)
    REFERENCES Veterinario(IdVeterinario),

    FOREIGN KEY(Cita)
    REFERENCES Cita(IdCita)
);

CREATE TABLE Vacuna(
    IdVacuna INT IDENTITY(1,1) PRIMARY KEY,
    NombreVacuna VARCHAR(100) NOT NULL
);

CREATE TABLE Vacuna_Mascota(
    IdVacunaMascota INT IDENTITY(1,1) PRIMARY KEY,
    Mascota INT NOT NULL,
    Vacuna INT NOT NULL,
    FechaAplicacion DATE NOT NULL,
    ProximaDosis DATE,

    FOREIGN KEY(Mascota)
    REFERENCES Mascota(IdMascota),

    FOREIGN KEY(Vacuna)
    REFERENCES Vacuna(IdVacuna)
);

INSERT INTO Rol (NombreRol)
VALUES ('Administrador'), ('Usuario'), ('Veterinario');

INSERT INTO Estado_Cita (NombreEstado)
VALUES ('Pendiente'), ('Confirmada'), ('Atendida'), ('Cancelada');

INSERT INTO Servicio
(NombreServicio,Precio,DuracionMinutos)
VALUES('Consulta General', 50000, 30),('Vacunacion', 40000, 20),('Bano', 30000, 45),
('Corte de Unas', 15000, 15),('Desparasitacion', 25000, 20),('Urgencia', 80000, 60);

SELECT * FROM Rol;
SELECT * FROM Estado_Cita;
SELECT * FROM Servicio;
SELECT * FROM Usuario;
SELECT * FROM Veterinario;
SELECT * FROM Mascota;
SELECT * FROM Persona;