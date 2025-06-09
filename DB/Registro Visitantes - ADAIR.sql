USE bibliotecaMain;

CREATE TABLE IF NOT EXISTS visitantes (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL,
    edad INT NOT NULL CHECK (edad >= 0),
    genero ENUM('Masculino', 'Femenino', 'Otro') NOT NULL,
    nivel_academico VARCHAR(100) NOT NULL,
    ocupacion VARCHAR(100) NOT NULL,
    discapacidad BOOLEAN NOT NULL,
    fecha_registro TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

SELECT * FROM visitantes;