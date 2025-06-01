-- Creación de la base de datos (si no existe)
CREATE DATABASE IF NOT EXISTS biblioteca;
USE biblioteca;

-- Tablas por rangos de edad (ahora con campo de fecha)
CREATE TABLE IF NOT EXISTS Fomento_AdultosM_60(
    Actividades INT NOT NULL,
    Cantidad_Hombres INT NOT NULL,
    Cantidad_Mujeres INT NOT NULL,
    FechaRegistro DATETIME DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE IF NOT EXISTS Fomento_Adultos30_59(
    Actividades INT NOT NULL,
    Cantidad_Hombres INT NOT NULL,
    Cantidad_Mujeres INT NOT NULL,
    FechaRegistro DATETIME DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE IF NOT EXISTS Fomento_AdultosJo_18_29(
    Actividades INT NOT NULL,
    Cantidad_Hombres INT NOT NULL,
    Cantidad_Mujeres INT NOT NULL,
    FechaRegistro DATETIME DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE IF NOT EXISTS Fomento_Adolescentes13_17(
    Actividades INT NOT NULL,
    Cantidad_Hombres INT NOT NULL,
    Cantidad_Mujeres INT NOT NULL,
    FechaRegistro DATETIME DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE IF NOT EXISTS Fomento_Niños0_12(
    Actividades INT NOT NULL,
    Cantidad_Hombres INT NOT NULL,
    Cantidad_Mujeres INT NOT NULL,
    FechaRegistro DATETIME DEFAULT CURRENT_TIMESTAMP
);

-- Tabla de totales (ahora con campo de última actualización)
CREATE TABLE IF NOT EXISTS Fomento_Totales(
    Total_Actividades INT DEFAULT 0,
    Total_Hombres INT DEFAULT 0,
    Total_Mujeres INT DEFAULT 0,
    UltimaActualizacion DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
);

-- Inicializar tabla de totales si está vacía
INSERT INTO Fomento_Totales (Total_Actividades, Total_Hombres, Total_Mujeres) 
VALUES (0, 0, 0)
ON DUPLICATE KEY UPDATE 
    Total_Actividades = VALUES(Total_Actividades),
    Total_Hombres = VALUES(Total_Hombres),
    Total_Mujeres = VALUES(Total_Mujeres);

-- Procedimiento almacenado para actualizar totales
DELIMITER //

DROP PROCEDURE IF EXISTS ActualizarTotalesFomento//

CREATE PROCEDURE ActualizarTotalesFomento()
BEGIN
    DECLARE total_act INT;
    DECLARE total_hombres INT;
    DECLARE total_mujeres INT;
    
    -- Calcular totales sumando todos los registros históricos
    SELECT 
        SUM(IFNULL(a60.Actividades, 0)) + SUM(IFNULL(a30.Actividades, 0)) + SUM(IFNULL(aj.Actividades, 0)) + 
            SUM(IFNULL(ad.Actividades, 0)) + SUM(IFNULL(ni.Actividades, 0)),
        SUM(IFNULL(a60.Cantidad_Hombres, 0)) + SUM(IFNULL(a30.Cantidad_Hombres, 0)) + SUM(IFNULL(aj.Cantidad_Hombres, 0)) + 
            SUM(IFNULL(ad.Cantidad_Hombres, 0)) + SUM(IFNULL(ni.Cantidad_Hombres, 0)),
        SUM(IFNULL(a60.Cantidad_Mujeres, 0)) + SUM(IFNULL(a30.Cantidad_Mujeres, 0)) + SUM(IFNULL(aj.Cantidad_Mujeres, 0)) + 
            SUM(IFNULL(ad.Cantidad_Mujeres, 0)) + SUM(IFNULL(ni.Cantidad_Mujeres, 0))
    INTO total_act, total_hombres, total_mujeres
    FROM 
        (SELECT SUM(Actividades) AS Actividades, SUM(Cantidad_Hombres) AS Cantidad_Hombres, 
                SUM(Cantidad_Mujeres) AS Cantidad_Mujeres FROM Fomento_AdultosM_60) a60,
        (SELECT SUM(Actividades) AS Actividades, SUM(Cantidad_Hombres) AS Cantidad_Hombres, 
                SUM(Cantidad_Mujeres) AS Cantidad_Mujeres FROM Fomento_Adultos30_59) a30,
        (SELECT SUM(Actividades) AS Actividades, SUM(Cantidad_Hombres) AS Cantidad_Hombres, 
                SUM(Cantidad_Mujeres) AS Cantidad_Mujeres FROM Fomento_AdultosJo_18_29) aj,
        (SELECT SUM(Actividades) AS Actividades, SUM(Cantidad_Hombres) AS Cantidad_Hombres, 
                SUM(Cantidad_Mujeres) AS Cantidad_Mujeres FROM Fomento_Adolescentes13_17) ad,
        (SELECT SUM(Actividades) AS Actividades, SUM(Cantidad_Hombres) AS Cantidad_Hombres, 
                SUM(Cantidad_Mujeres) AS Cantidad_Mujeres FROM Fomento_Niños0_12) ni;
    
    -- Actualizar la tabla de totales
    UPDATE Fomento_Totales 
    SET 
        Total_Actividades = total_act,
        Total_Hombres = total_hombres,
        Total_Mujeres = total_mujeres,
        UltimaActualizacion = CURRENT_TIMESTAMP;
END//

DELIMITER ;

-- Triggers para actualizar totales después de cada inserción
DELIMITER //

DROP TRIGGER IF EXISTS Totales_Fomento_AdultosM_60//
DROP TRIGGER IF EXISTS Totales_Fomento_Adultos30_59//
DROP TRIGGER IF EXISTS Totales_Fomento_AdultosJo_18_29//
DROP TRIGGER IF EXISTS Totales_Fomento_Adolescentes13_17//
DROP TRIGGER IF EXISTS Totales_Fomento_Niños0_12//

CREATE TRIGGER Totales_Fomento_AdultosM_60
AFTER INSERT ON Fomento_AdultosM_60
FOR EACH ROW
BEGIN
    CALL ActualizarTotalesFomento();
END//

CREATE TRIGGER Totales_Fomento_Adultos30_59
AFTER INSERT ON Fomento_Adultos30_59
FOR EACH ROW
BEGIN
    CALL ActualizarTotalesFomento();
END//

CREATE TRIGGER Totales_Fomento_AdultosJo_18_29
AFTER INSERT ON Fomento_AdultosJo_18_29
FOR EACH ROW
BEGIN
    CALL ActualizarTotalesFomento();
END//

CREATE TRIGGER Totales_Fomento_Adolescentes13_17
AFTER INSERT ON Fomento_Adolescentes13_17
FOR EACH ROW
BEGIN
    CALL ActualizarTotalesFomento();
END//

CREATE TRIGGER Totales_Fomento_Niños0_12
AFTER INSERT ON Fomento_Niños0_12
FOR EACH ROW
BEGIN
    CALL ActualizarTotalesFomento();
END//

DELIMITER ;

-- Vista para reportes consolidados
CREATE OR REPLACE VIEW Vista_Fomento_Consolidado AS
SELECT 
    'Adultos 60+' AS Rango_Edad,
    SUM(Actividades) AS Total_Actividades,
    SUM(Cantidad_Hombres) AS Total_Hombres,
    SUM(Cantidad_Mujeres) AS Total_Mujeres,
    COUNT(*) AS Registros
FROM Fomento_AdultosM_60
UNION ALL
SELECT 
    'Adultos 30-59' AS Rango_Edad,
    SUM(Actividades) AS Total_Actividades,
    SUM(Cantidad_Hombres) AS Total_Hombres,
    SUM(Cantidad_Mujeres) AS Total_Mujeres,
    COUNT(*) AS Registros
FROM Fomento_Adultos30_59
UNION ALL
SELECT 
    'Jóvenes 18-29' AS Rango_Edad,
    SUM(Actividades) AS Total_Actividades,
    SUM(Cantidad_Hombres) AS Total_Hombres,
    SUM(Cantidad_Mujeres) AS Total_Mujeres,
    COUNT(*) AS Registros
FROM Fomento_AdultosJo_18_29
UNION ALL
SELECT 
    'Adolescentes 13-17' AS Rango_Edad,
    SUM(Actividades) AS Total_Actividades,
    SUM(Cantidad_Hombres) AS Total_Hombres,
    SUM(Cantidad_Mujeres) AS Total_Mujeres,
    COUNT(*) AS Registros
FROM Fomento_Adolescentes13_17
UNION ALL
SELECT 
    'Niños 0-12' AS Rango_Edad,
    SUM(Actividades) AS Total_Actividades,
    SUM(Cantidad_Hombres) AS Total_Hombres,
    SUM(Cantidad_Mujeres) AS Total_Mujeres,
    COUNT(*) AS Registros
FROM Fomento_Niños0_12;

-- Procedimiento para limpiar datos (opcional)
DELIMITER //

CREATE PROCEDURE LimpiarDatosFomento()
BEGIN
    TRUNCATE TABLE Fomento_AdultosM_60;
    TRUNCATE TABLE Fomento_Adultos30_59;
    TRUNCATE TABLE Fomento_AdultosJo_18_29;
    TRUNCATE TABLE Fomento_Adolescentes13_17;
    TRUNCATE TABLE Fomento_Niños0_12;
    
    UPDATE Fomento_Totales 
    SET 
        Total_Actividades = 0,
        Total_Hombres = 0,
        Total_Mujeres = 0,
        UltimaActualizacion = CURRENT_TIMESTAMP;
END//

DELIMITER ;

CALL ActualizarTotalesFomento();

SELECT * FROM Fomento_Totales;
SELECT * FROM Fomento_AdultosM_60;
SELECT * FROM Fomento_Adultos30_59;
SELECT * FROM Fomento_AdultosJo_18_29;
SELECT * FROM Fomento_Adolescentes13_17;
SELECT * FROM Fomento_Niños0_12;