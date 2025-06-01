USE biblioteca;

-- Libros
CREATE TABLE libros(
	id INT PRIMARY KEY AUTO_INCREMENT NOT NULL,
    nombre_libro VARCHAR(100) NOT NULL,
    autor_libro VARCHAR(80) NOT NULL,
    editorial VARCHAR(50) NOT NULL,
    isbn INT NOT NULL,
    año_publicacion DATE NOT NULL,
    género_libro VARCHAR(100) NOT NULL
);