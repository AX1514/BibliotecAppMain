USE biblioteca;

-- Nivel Academico
CREATE TABLE Nivel_Academico(
Id_Nivel_Academico INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
Nivel_Academico VARCHAR(100) NOT NULL
);

/*
Preescolar
Primaria
Secundaria
Bachillerato_Preparatoria
Licenciatura
Posgrado
*/

-- Ocupacion
CREATE TABLE Ocupacion(
Id_Ocupacion INT NOT NULL AUTO_INCREMENT PRIMARY KEY, 
Ocupacion VARCHAR(100) NOT NULL
);

/*
Hogar
Estudiante
Empleado o Trabajador
Desocupado
*/

-- Genero
CREATE TABLE Genero(
Id_Genero INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
Genero VARCHAR(10) NOT NULL
);

-- Usuarios
CREATE TABLE Usuarios(
ID_Usuario INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
Nombre_Usuario VARCHAR(100) NOT NULL,
Edad INT NOT NULL,
Genero ENUM ('Hombre', 'Mujer'),
Discapacidad BOOLEAN,
Id_Nivel_Academico INT NOT NULL,
Id_Ocupacion INT NOT NULL,
FOREIGN KEY (Id_Nivel_Academico) REFERENCES Nivel_Academico(Id_Nivel_Academico),
FOREIGN KEY (Id_Ocupacion) REFERENCES Ocupacion(Id_Ocupacion)
);

SELECT U.Nombre_Usuario, U.Edad, U.Genero, U.Discapacidad, NA.Nivel_Academico AS Nivel_Academico, O.Nombre AS Ocupacion
FROM Usuarios U
JOIN Nivel_Academico NA ON U.Id_Nivel_Academico = NA.Id_Nivel_Academico
JOIN Ocupacion O ON U.Id_Ocupacion = O.Id_Ocupacion;
