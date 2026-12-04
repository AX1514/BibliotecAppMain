CREATE DATABASE IF NOT EXISTS bibliotecaMain;
USE bibliotecaMain;

CREATE TABLE IF NOT EXISTS materiales (
    id INT AUTO_INCREMENT PRIMARY KEY,
    coleccion_general INT NOT NULL DEFAULT 0,
    coleccion_consulta INT NOT NULL DEFAULT 0,
    coleccion_infantil INT NOT NULL DEFAULT 0,
    publicaciones INT NOT NULL DEFAULT 0,
    audiovisual INT NOT NULL DEFAULT 0,
    ludoteca INT NOT NULL DEFAULT 0,
    braille INT NOT NULL DEFAULT 0,
    coleccion_estatal INT NOT NULL DEFAULT 0,
    coleccion_especial INT NOT NULL DEFAULT 0,
    otra VARCHAR(255) NULL
);

CREATE TABLE IF NOT EXISTS asistentes (
    id INT AUTO_INCREMENT PRIMARY KEY,
    actividad INT NOT NULL DEFAULT 0,
    categoria_edad VARCHAR(100) NOT NULL,
    hombres INT NOT NULL DEFAULT 0,
    mujeres INT NOT NULL DEFAULT 0,
    total INT NOT NULL DEFAULT 0,
    observaciones TEXT NULL,
    fecha_registro DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE IF NOT EXISTS reportes_mensuales (
    id INT AUTO_INCREMENT PRIMARY KEY,
    entidad VARCHAR(150) NOT NULL,
    nombre_biblioteca VARCHAR(150) NOT NULL,
    localidad VARCHAR(150) NOT NULL,
    municipio VARCHAR(150) NOT NULL,
    nombre_encargado VARCHAR(150) NOT NULL,
    mes_reportar VARCHAR(100) NOT NULL,
    fecha DATE NOT NULL,
    no_coleccion INT NOT NULL DEFAULT 0,
    observaciones TEXT NULL,
    usuario_registro VARCHAR(100) NULL,
    creado_en DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
);