USE biblioteca;

-- Datos de Identificacion 

CREATE TABLE Entidades(
Id_Entidad INT PRIMARY KEY AUTO_INCREMENT NOT NULL,
Nombre_Entidad VARCHAR(100) NOT NULL
);

CREATE TABLE Localidades(
Id_Localidad INT PRIMARY KEY AUTO_INCREMENT NOT NULL,
Nombre_Localidad VARCHAR(100) NOT NULL
);

CREATE TABLE Municipios(
Id_Municipio INT PRIMARY KEY AUTO_INCREMENT NOT NULL,
Nombre_Municipio VARCHAR(100) NOT NULL
);

CREATE TABLE Bibliotecas(
Id_Biblioteca INT PRIMARY KEY AUTO_INCREMENT NOT NULL,
Nombre_Biblioteca VARCHAR(100) NOT NULL
);

CREATE TABLE Encargados(
Id_Encargado INT PRIMARY KEY AUTO_INCREMENT NOT NULL,
Nombre_Encargado VARCHAR(100) NOT NULL
);

CREATE TABLE Mes_Reporte(
Id_Mes INT PRIMARY KEY AUTO_INCREMENT NOT NULL,
Nombre_Mes VARCHAR(50) NOT NULL
);

CREATE TABLE Reporte_Biblioteca(
Id_Reporte INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
Id_Entidad INT NOT NULL,
Id_Localidad INT NOT NULL,
Id_Municipio INT NOT NULL,
Id_Biblioteca INT NOT NULL,
Id_Encargado INT NOT NULL,
Id_Mes INT NOT NULL,
Fecha DATE,
Num_Coleccion INT NOT NULL,
FOREIGN KEY (Id_Entidad) REFERENCES Entidades(Id_Entidad),
FOREIGN KEY (Id_Localidad) REFERENCES Localidades(Id_Localidad),
FOREIGN KEY (Id_Municipio) REFERENCES Municipios(Id_Municipio),
FOREIGN KEY (Id_Biblioteca) REFERENCES Bibliotecas(Id_Biblioteca),
FOREIGN KEY (Id_Encargado) REFERENCES Encargados(Id_Encargado),
FOREIGN KEY (Id_Mes) REFERENCES Mes_Reporte(Id_Mes)
);

SELECT RB.Id_Reporte, E.Nombre_Entidad AS Entidad, L.Nombre_Localidad AS Localidad, M.Nombre_Municipio AS Municipio,
       B.Nombre_Biblioteca AS Biblioteca, En.Nombre_Encargado AS Encargado, MR.Nombre_Mes AS Mes, RB.Fecha, RB.Num_Coleccion
FROM Reporte_Biblioteca RB
JOIN Entidades E ON RB.Id_Entidad = E.Id_Entidad
JOIN Localidades L ON Rb.Id_Localidad = L.Id_Localidad
JOIN Municipios M ON RB.Id_Municipio = M.Id_Municipio
JOIN Bibliotecas B ON EB.Id_Biblioteca = B.Id_Biblioteca
JOIN Encargados EN ON RB.Id_Encargado = EN.Id_Encargado
JOIN Mes_Reporte MR ON RB.Id_Mes = MR.Id_Mes;