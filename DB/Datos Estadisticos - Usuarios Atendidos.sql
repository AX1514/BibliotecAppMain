USE biblioteca;

-- Datos Estadisticos
	-- Usuarios Atendidos	
CREATE TABLE Usuarios_Atendidos (
    Id_UA INT PRIMARY KEY AUTO_INCREMENT,
    Rango_Edad VARCHAR(50),
    Hombres INT DEFAULT 0,
    Mujeres INT DEFAULT 0,
    Total INT DEFAULT 0
);

-- Trigger para actualizar los usuarios atendidos
DELIMITER $$
CREATE TRIGGER Actualizar_Usuarios_Atendidos
AFTER INSERT ON Usuarios
FOR EACH ROW BEGIN

    -- Determinar el rango de edad del usuario
    DECLARE Categoria_Edad VARCHAR(50);
    IF NEW.Edad >= 60 THEN
        SET Categoria_Edad = 'Adultos mayores de 60 años';
    ELSEIF NEW.Edad BETWEEN 30 AND 59 THEN
        SET Categoria_Edad = 'Adultos entre 30 y 59 años';
    ELSEIF NEW.Edad BETWEEN 18 AND 29 THEN
        SET Categoria_Edad = 'Adultos jóvenes entre 18 y 29 años';
    ELSEIF NEW.Edad BETWEEN 13 AND 17 THEN
        SET Categoria_Edad = 'Adolescentes entre 13 y 17 años';
    ELSE
        SET Categoria_Edad = 'Niños entre 0 y 12 años';
    END IF;
    
    -- Actualizar el conteo
    IF NEW.Genero = 'Hombre' THEN
        UPDATE Usuarios_Atendidos SET Hombres = Hombres + 1, Total = Total + 1 WHERE Rango_Edad = Categoria_Edad;
    ELSE
        UPDATE Usuarios_Atendidos SET Mujeres = Mujeres + 1, Total = Total + 1 WHERE Rango_Edad = Categoria_Edad;
    END IF;
END$$
DELIMITER ;
