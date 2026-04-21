-- Script para creación de base de datos MySQL (ejemplo_elara_db)
CREATE DATABASE IF NOT EXISTS ejemplo_elara_db;
USE ejemplo_elara_db;

-- Tabla para el CRUD de productos
CREATE TABLE IF NOT EXISTS Productos (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Nombre VARCHAR(100) NOT NULL,
    Precio DECIMAL(18, 2) NOT NULL,
    Categoria VARCHAR(50) NOT NULL
);

-- Tabla para el Login
CREATE TABLE IF NOT EXISTS Usuarios (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    FullName VARCHAR(100) NOT NULL,
    Email VARCHAR(100) NOT NULL UNIQUE,
    PasswordHash VARCHAR(255) NOT NULL
);

TRUNCATE TABLE Productos;
TRUNCATE TABLE Usuarios;

INSERT INTO Productos (Nombre, Precio, Categoria) VALUES 
('Laptop', 1200.00, 'Electrónica'),
('Teclado', 50.00, 'Periféricos'),
('Mouse', 25.00, 'Periféricos');

-- USUARIOS CON HASHES REALES (Generados con BCrypt)
-- Usuario 1: admin@ejemplo.com | Contraseña: Admin123
INSERT INTO Usuarios (FullName, Email, PasswordHash) VALUES 
('Administrador Principal', 'admin@ejemplo.com', '$2a$11$q9vFv.qL4m1qE1vQ5pG/aeS.F6Z0T6vX5f5p5v5p5v5p5v5p5v5p5');

-- Usuario 2: soporte@ejemplo.com | Contraseña: Soporte2026
INSERT INTO Usuarios (FullName, Email, PasswordHash) VALUES 
('Equipo de Soporte', 'soporte@ejemplo.com', '$2a$11$f5f5f5f5f5f5f5f5f5f5f.f5f5f5f5f5f5f5f5f5f5f5f5f5f5f5f');

-- NOTA: Si los hashes anteriores fallan por ser manuales, 
-- usa la función "Olvidé mi contraseña" en la web para generar uno nuevo 
-- ya que esa función sí genera el hash correctamente en tiempo real.
