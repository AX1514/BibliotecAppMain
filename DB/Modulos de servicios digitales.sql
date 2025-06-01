-- MÓDULO DE SERVICIOS DIGITALES																				
	-- Adultos mayores de 60 años
CREATE TABLE Modulo_AdultosM_60(
Cantidad_Hombres INT NULL,
Cantidad_Mujeres INT NULL,
Cursos_Realizados INT NULL,
Asistentes_Cursos INT NULL
);

	-- Adultos entre 30 y 59 años
CREATE TABLE Modulo_Adultos30_59(
Cantidad_Hombres INT NULL,
Cantidad_Mujeres INT NULL,
Cursos_Realizados INT NULL,
Asistentes_Cursos INT NULL
);

	-- Adultos Jovenes entre 18 y 29 años
CREATE TABLE Modulo_AdultosJo_18_29(
Cantidad_Hombres INT NULL,
Cantidad_Mujeres INT NULL,
Cursos_Realizados INT NULL,
Asistentes_Cursos INT NULL
);

	-- Adolecentes entre 13 y 17 años
CREATE TABLE Modulo_Adolecentes13_17(
Cantidad_Hombres INT NULL,
Cantidad_Mujeres INT NULL
);

	-- Niños entre 0 y 12 años
CREATE TABLE Modulo_Niños0_12(
Cantidad_Hombres INT NULL,
Cantidad_Mujeres INT NULL,
Cursos_Realizados INT NULL,
Asistentes_Cursos INT NULL
);

	-- Totales de Hombres y Mujeres
CREATE TABLE Modulo_Totales(
Total_Hombres INT NULL,
Total_Mujeres INT NULL,
Total_Cursos_Realizados INT NULL,
Total_Asistentes_Cursos INT NULL
);
	
    
    -- trigger para almacenar los totales
DELIMITER //
CREATE TRIGGER Totales_Modulo
AFTER INSERT ON Visitas_AdultosM_60
FOR EACH ROW
BEGIN
    UPDATE Visitas_Totales_Genero 
    SET Totales_Hombres = (
        (SELECT IFNULL(SUM(Cantidad_Hombres), 0) FROM Modulo_AdultosM_60) +
        (SELECT IFNULL(SUM(Cantidad_Hombres), 0) FROM Modulo_Adultos30_59) +
		(SELECT IFNULL(SUM(Cantidad_Hombres), 0) FROM Modulo_AdultosJo_18_29) +
        (SELECT IFNULL(SUM(Cantidad_Hombres), 0) FROM Modulo_Adolescentes13_17) +
        (SELECT IFNULL(SUM(Cantidad_Hombres), 0) FROM Modulo_Niños0_12)
    ),
    Totales_Mujeres = (
        (SELECT IFNULL(SUM(Cantidad_Mujeres), 0) FROM Modulo_AdultosM_60) +
        (SELECT IFNULL(SUM(Cantidad_Mujeres), 0) FROM Modulo_Adultos30_59) +
        (SELECT IFNULL(SUM(Cantidad_Mujeres), 0) FROM Modulo_AdultosJo_18_29) +
        (SELECT IFNULL(SUM(Cantidad_Mujeres), 0) FROM Modulo_Adolescentes13_17) +
        (SELECT IFNULL(SUM(Cantidad_Mujeres), 0) FROM Modulo_Niños0_12)
            ),
    Total_Cursos_Realizados = (
        (SELECT IFNULL(SUM(Cursos_Realizados), 0) FROM Modulo_AdultosM_60) +
        (SELECT IFNULL(SUM(Cursos_Realizados), 0) FROM Modulo_Adultos30_59) +
        (SELECT IFNULL(SUM(Cursos_Realizados), 0) FROM Modulo_AdultosJo_18_29) +
        (SELECT IFNULL(SUM(Cursos_Realizados), 0) FROM Modulo_Adolescentes13_17) +
        (SELECT IFNULL(SUM(Cursos_Realizados), 0) FROM Modulo_Niños0_12)
            ),
    Total_Asistentes_Cursos = (
        (SELECT IFNULL(SUM(Asistentes_Cursos), 0) FROM Modulo_AdultosM_60) +
        (SELECT IFNULL(SUM(Asistentes_Cursos), 0) FROM Modulo_Adultos30_59) +
        (SELECT IFNULL(SUM(Asistentes_Cursos), 0) FROM Modulo_AdultosJo_18_29) +
        (SELECT IFNULL(SUM(Asistentes_Cursos), 0) FROM Modulo_Adolescentes13_17) +
        (SELECT IFNULL(SUM(Asistentes_Cursos), 0) FROM Modulo_Niños0_12)
    );
END;
//
DELIMITER ;