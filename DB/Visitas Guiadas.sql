-- Visitas Guiadas
	-- Adultos mayores de 60 años
CREATE TABLE Visitas_AdultosM_60(
Cantidad_Hombres INT NULL,
Cantidad_Mujeres INT NULL
);

	-- Adultos entre 30 y 59 años
CREATE TABLE Visitas_Adultos30_59(
Cantidad_Hombres INT NULL,
Cantidad_Mujeres INT NULL
);

	-- Adultos Jovenes entre 18 y 29 años
CREATE TABLE Visitas_AdultosJo_18_29(
Cantidad_Hombres INT NULL,
Cantidad_Mujeres INT NULL
);

	-- Adolecentes entre 13 y 17 años
CREATE TABLE Visitas_Adolecentes13_17(
Cantidad_Hombres INT NULL,
Cantidad_Mujeres INT NULL
);

	-- Niños entre 0 y 12 años
CREATE TABLE Visitas_Niños0_12(
Cantidad_Hombres INT NULL,
Cantidad_Mujeres INT NULL
);

	-- Totales de Hombres y Mujeres
CREATE TABLE Visitas_Totales_Genero(
Total_Hombres INT NULL,
Total_Mujeres INT NULL
);
	
    -- Totales de los dos generos
CREATE TABLE Visitas_Totales(
Total_General INT NULL
);

	-- Trigger para sumar los totales dependiendo del genero
DELIMITER //
CREATE TRIGGER Totales_Visitas
AFTER INSERT ON Visitas_AdultosM_60
FOR EACH ROW
BEGIN
    UPDATE Visitas_Totales_Genero 
    SET Totales_Hombres = (
        (SELECT IFNULL(SUM(Cantidad_Hombres), 0) FROM Visitas_AdultosM_60) +
        (SELECT IFNULL(SUM(Cantidad_Hombres), 0) FROM Visitas_Adultos30_59) +
		(SELECT IFNULL(SUM(Cantidad_Hombres), 0) FROM Visitas_AdultosJo_18_29) +
        (SELECT IFNULL(SUM(Cantidad_Hombres), 0) FROM Visitas_Adolescentes13_17) +
        (SELECT IFNULL(SUM(Cantidad_Hombres), 0) FROM Visitas_Niños0_12)
    ),
    Totales_Mujeres = (
        (SELECT IFNULL(SUM(Cantidad_Mujeres), 0) FROM Visitas_AdultosM_60) +
        (SELECT IFNULL(SUM(Cantidad_Mujeres), 0) FROM Visitas_Adultos30_59) +
        (SELECT IFNULL(SUM(Cantidad_Mujeres), 0) FROM Visitas_AdultosJo_18_29) +
        (SELECT IFNULL(SUM(Cantidad_Mujeres), 0) FROM Visitas_Adolescentes13_17) +
        (SELECT IFNULL(SUM(Cantidad_Mujeres), 0) FROM Visitas_Niños0_12)
    );
END;
//
DELIMITER ;

-- Trigger para sumar los datos de la tabla de totales por genero
DELIMITER //
CREATE TRIGGER actualizar_suma_totales
AFTER UPDATE ON Visitas_Totales_Genero 
FOR EACH ROW
BEGIN
    UPDATE Visitas_Totales
    SET Total_General = NEW.Total_Hombres + NEW.Total_Mujeres;
END;
//
DELIMITER ;