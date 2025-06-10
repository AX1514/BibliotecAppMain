USE bibliotecaMain;

CREATE TABLE ServiciosDigitales (
    id INT AUTO_INCREMENT PRIMARY KEY,
    categoria_edad ENUM(
        'Adultos mayores de 60 años',
        'Adultos entre 30 y 59 años',
        'Adultos jóvenes entre 18 y 29 años',
        'Adolescentes entre 13 y 17 años',
        'Niños entre 0 y 12 años'
    ),
    hombres INT DEFAULT 0,
    mujeres INT DEFAULT 0,
    cursos_realizados INT DEFAULT 0,
    asistentes_a_cursos INT DEFAULT 0,
    total INT GENERATED ALWAYS AS (hombres + mujeres) STORED,
    fecha_registro TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

SELECT * FROM ServiciosDigitales;