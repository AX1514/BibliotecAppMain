CREATE DATABASE bibliotecaMain;
USE bibliotecaMain;

CREATE TABLE rango_edad (
    id INT AUTO_INCREMENT PRIMARY KEY,
    descripcion VARCHAR(50) NOT NULL
);

CREATE TABLE asistencia (
    id INT AUTO_INCREMENT PRIMARY KEY,
    fecha_registro DATETIME DEFAULT CURRENT_TIMESTAMP,
    rango_edad_id INT,
    genero ENUM('Hombre', 'Mujer'),
    cantidad INT DEFAULT 0,
    FOREIGN KEY (rango_edad_id) REFERENCES rango_edad(id)
);

INSERT INTO rango_edad (descripcion) VALUES
('Adultos mayores de 60 años'),
('Adultos entre 30 y 59 años'),
('Adultos jóvenes entre 18 y 29 años'),
('Adolescentes entre 13 y 17 años'),
('Niños entre 0 y 12 años');

SELECT * FROM rango_edad;
SELECT * FROM asistencia;