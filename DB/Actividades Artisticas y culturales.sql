-- ACTIVIDADES ARTÍSTICAS Y  CULTURALES																		
	-- Adultos mayores de 60 años
CREATE TABLE Artisticas_AdultosM_60(
Actividades INT NULL,
Cantidad_Hombres INT NULL,
Cantidad_Mujeres INT NULL
);

	-- Adultos entre 30 y 59 años
CREATE TABLE Artisticas_Adultos30_59(
Actividades INT NULL,
Cantidad_Hombres INT NULL,
Cantidad_Mujeres INT NULL
);

	-- Adultos Jovenes entre 18 y 29 años
CREATE TABLE Artisticas_AdultosJo_18_29(
Actividades INT NULL,
Cantidad_Hombres INT NULL,
Cantidad_Mujeres INT NULL
);

	-- Adolescentes entre 13 y 17 años
CREATE TABLE Artisticas_Adolescentes13_17(
Actividades INT NULL,
Cantidad_Hombres INT NULL,
Cantidad_Mujeres INT NULL
);

	-- Niños entre 0 y 12 años
CREATE TABLE Artisticas_Niños0_12(
Actividades INT NULL,
Cantidad_Hombres INT NULL,
Cantidad_Mujeres INT NULL
);

	-- Totales de Hombres y Mujeres
CREATE TABLE Artisticas_Totales(
Total_Hombres INT NULL,
Total_Mujeres INT NULL
);

		-- Trigger para sumar los totales dependiendo del genero
DELIMITER //
CREATE TRIGGER Totales_Artisticas
AFTER INSERT ON Artisticas_AdultosM_60
FOR EACH ROW
BEGIN
    UPDATE Artisticas_Totales
    SET Totales_Hombres = (
        (SELECT IFNULL(SUM(Cantidad_Hombres), 0) FROM Artisticas_AdultosM_60) +
        (SELECT IFNULL(SUM(Cantidad_Hombres), 0) FROM Artisticas_Adultos30_59) +
		(SELECT IFNULL(SUM(Cantidad_Hombres), 0) FROM Artisticas_AdultosJo_18_29) +
        (SELECT IFNULL(SUM(Cantidad_Hombres), 0) FROM Artisticas_Adolescentes13_17) +
        (SELECT IFNULL(SUM(Cantidad_Hombres), 0) FROM Artisticas_Niños0_12)
    ),
    Totales_Mujeres = (
        (SELECT IFNULL(SUM(Cantidad_Mujeres), 0) FROM Artisticas_AdultosM_60) +
        (SELECT IFNULL(SUM(Cantidad_Mujeres), 0) FROM Artisticas_Adultos30_59) +
        (SELECT IFNULL(SUM(Cantidad_Mujeres), 0) FROM Artisticas_AdultosJo_18_29) +
        (SELECT IFNULL(SUM(Cantidad_Mujeres), 0) FROM Artisticas_Adolescentes13_17) +
        (SELECT IFNULL(SUM(Cantidad_Mujeres), 0) FROM Artisticas_Niños0_12)
    );
END;
//
DELIMITER ;
