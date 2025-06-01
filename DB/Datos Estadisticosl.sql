USE biblioteca;

-- Prestamos
CREATE TABLE Prestamos(
Id_Prestamos INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
Coleccion VARCHAR(100) NOT NULL,
Id_Coleccion INT NOT NULL,
FOREIGN KEY (Id_Coleccion) REFERENCES Mats_Utilizados(Id_Coleccion)
);

-- Materiales Utilizados
CREATE TABLE Mats_Utilizados(
Id_Coleccion INT NOT NULL AUTO_INCREMENT PRIMARY KEY, 
Coleccion_General_000_900 INT NULL,
Coleccion_Consulta_C000_C900 INT NULL,
Coleccion_Infantil_IC000_IC900 INT NULL
);

-- Materiales de servicios complementarios (Solo en algunas bibliotecas)
CREATE TABLE Servicios_Completarios(
Id_Servicio INT PRIMARY KEY AUTO_INCREMENT,
Servicio_Complementario VARCHAR(100)
);

/*
Publicaciones_Periodicas
Audiovisual 
Ludoteca
Braille 
Coleccion_Estatal
Coleccion_Espacial
Otra, Cual?
*/

-- Servicio de prestamo a domicilio
CREATE TABLE Prestamos_Domicilio(
Credenciales_Expedidas INT NULL,
Libros_Domicilio INT NULL
);

CREATE TABLE Prestamos (
    Id_Prestamo INT PRIMARY KEY AUTO_INCREMENT,
    Id_Usuario INT,
    Id_Libro INT,
    Id_Coleccion INT NOT NULL,
    Fecha_Prestamo DATE,
    Fecha_Devolucion DATE,
    Estado ENUM('Prestado', 'Devuelto'),
    FOREIGN KEY (Id_Usuario) REFERENCES Usuarios(Id_Usuario),
    FOREIGN KEY (Libro_ID) REFERENCES Libros(ID),
    FOREIGN KEY (Id_Coleccion) REFERENCES Mats_Utilizados(Id_Coleccion)
);
