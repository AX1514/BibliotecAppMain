USE bibliotecaMain;

-- Crear tabla de grupo de edad (opcional, para normalización)
CREATE TABLE GrupoEdad (
    id INTEGER PRIMARY KEY AUTO_INCREMENT,
    descripcion VARCHAR(50) NOT NULL
);

-- Insertar los grupos de edad
INSERT INTO GrupoEdad (descripcion) VALUES 
    ('Niños entre 0 y 12 años'),
    ('Adolescentes entre 13 y 17 años'),
    ('Adultos jóvenes entre 18 y 29 años'),
    ('Adultos entre 30 y 59 años'),
    ('Adultos mayores de 60 años');

-- Crear tabla principal de registros de lectura
CREATE TABLE LecturaAsistentes (
    id INTEGER PRIMARY KEY AUTO_INCREMENT,
    fecha DATE NOT NULL,
    grupo_edad_id INTEGER NOT NULL,
    actividades INTEGER DEFAULT 0,
    hombres INTEGER DEFAULT 0,
    mujeres INTEGER DEFAULT 0,
    FOREIGN KEY (grupo_edad_id) REFERENCES GrupoEdad(id)
);


SELECT SUM(actividades) AS total_actividades FROM LecturaAsistentes;

SELECT 
    SUM(hombres) AS total_hombres,
    SUM(mujeres) AS total_mujeres
FROM LecturaAsistentes;

SELECT 
    SUM(hombres + mujeres) AS total_asistentes
FROM LecturaAsistentes;
