create database biblioteca;
USE biblioteca;

CREATE TABLE materiales (
    id INT AUTO_INCREMENT PRIMARY KEY,
    coleccion_general INT NOT NULL,
    coleccion_consulta INT NOT NULL,
    coleccion_infantil INT NOT NULL,
    publicaciones INT NOT NULL,
    audiovisual INT NOT NULL,
    ludoteca INT NOT NULL,
    braille INT NOT NULL,
    coleccion_estatal INT NOT NULL,
    coleccion_especial INT NOT NULL,
    otra VARCHAR(255)
);

CREATE TABLE servicioPrestamo (
	idPrestamo int auto_increment primary key,
	nombreLibro varchar(50),
	fechaPrestamo date
);

CREATE TABLE Asistentes (
    id INT AUTO_INCREMENT PRIMARY KEY,
    actividad VARCHAR(255),
    categoria_edad ENUM('Adultos mayores de 60 años', 'Adultos entre 30 y 59 años', 'Adultos jóvenes entre 18 y 29 años','Adolescentes entre 13 y 17 años', 'Niños entre 0 y 12 años'),
    hombres INT DEFAULT 0,
    mujeres INT DEFAULT 0,
    total INT GENERATED ALWAYS AS (hombres + mujeres),
    observaciones TEXT,
    fecha_registro TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);