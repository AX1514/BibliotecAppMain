CREATE DATABASE Heriberto_Sainz_Aguilar;
USE Heriberto_Sainz_Aguilar;
-- DROP DATABASE Heriberto_Sainz_Aguilar; 

-- Datos de Identificacion 
CREATE TABLE Entidades(
Id_Entidad INT PRIMARY KEY AUTO_INCREMENT NOT NULL,
Nombre_Entidad VARCHAR(100) NOT NULL
);

CREATE TABLE Localidad(
Id_Localidad INT PRIMARY KEY AUTO_INCREMENT NOT NULL,
Nombre_Localidad VARCHAR(100) NOT NULL
);

CREATE TABLE Municipio(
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

CREATE TABLE Datos_De_Identificacion(
Entidad VARCHAR(100) NOT NULL,
Localidad VARCHAR(100) NOT NULL,
Municipio VARCHAR(100) NOT NULL,
Nombre_Biblioteca VARCHAR(100) NOT NULL,
No_Coleccion INT NOT NULL,
Nombre_Encargado VARCHAR(100) NOT NULL,
Mes_Reporte VARCHAR(100) NOT NULL,
Fecha DATE NOT NULL
);

-- Datos Estadisticos
	-- Usuarios Atendidos	
		-- Adultos mayores de 60 años
CREATE TABLE Atendidos_AdultosM_60(
Cantidad_Hombres INT NULL,
Discapacitados_Hombres INT NULL,
Cantidad_Mujeres INT NULL,
Discapacitados_Mujeres INT NULL
);

		-- Adultos entre 30 y 59 años
CREATE TABLE Atendidos_Adultos30_59(
Cantidad_Hombres INT NULL,
Discapacitados_Hombres INT NULL,
Cantidad_Mujeres INT NULL,
Discapacitados_Mujeres INT NULL
);

		-- Adultos Jovenes entre 18 y 29 años
CREATE TABLE Atendidos_AdultosJo_18_29(
Cantidad_Hombres INT NULL,
Discapacitados_Hombres INT NULL,
Cantidad_Mujeres INT NULL,
Discapacitados_Mujeres INT NULL
);

		-- Adolecentes entre 13 y 17 años
CREATE TABLE Atendidos_Adolecentes13_17(
Cantidad_Hombres INT NULL,
Discapacitados_Hombres INT NULL,
Cantidad_Mujeres INT NULL,
Discapacitados_Mujeres INT NULL
);

		-- Niños entre 0 y 12 años
CREATE TABLE Atendidos_Niños0_12(
Cantidad_Hombres INT NULL,
Discapacitados_Hombres INT NULL,
Cantidad_Mujeres INT NULL,
Discapacitados_Mujeres INT NULL
);

		-- Totales de Hombres y Mujeres
CREATE TABLE Atendidos_Totales_Genero(
Total_Hombres INT NULL,
Total_Mujeres INT NULL
);
		
        -- Totales de Discapacitados por genero
CREATE TABLE Atendidos_Discapacitados_Totales_Genero(
Total_Hombres INT NULL,
Total_Mujeres INT NULL
);
	
		-- Totales de los dos generos
CREATE TABLE Atendidos_Totales(
Total_General INT NULL
);

		-- Trigger para sumar los datos por genero
DELIMITER //
CREATE TRIGGER Actualizar_Totales_Atendidos
AFTER INSERT ON Atendidos_AdultosM_60
FOR EACH ROW
BEGIN
    UPDATE Atendidos_Totales_Genero 
    SET Totales_Hombres = (
        (SELECT IFNULL(SUM(Cantidad_Hombres), 0) FROM Atendidos_AdultosM_60) +
        (SELECT IFNULL(SUM(Cantidad_Hombres), 0) FROM Atendidos_Adultos30_59) +
		(SELECT IFNULL(SUM(Cantidad_Hombres), 0) FROM Atendidos_AdultosJo_18_29) +
        (SELECT IFNULL(SUM(Cantidad_Hombres), 0) FROM Atendidos_Adolescentes13_17) +
        (SELECT IFNULL(SUM(Cantidad_Hombres), 0) FROM Atendidos_Niños0_12)
    ),
    Totales_Mujeres = (
        (SELECT IFNULL(SUM(Cantidad_Mujeres), 0) FROM Atendidos_AdultosM_60) +
        (SELECT IFNULL(SUM(Cantidad_Mujeres), 0) FROM VAtendidos_Adultos30_59) +
        (SELECT IFNULL(SUM(Cantidad_Mujeres), 0) FROM Atendidos_AdultosJo_18_29) +
        (SELECT IFNULL(SUM(Cantidad_Mujeres), 0) FROM Atendidos_Adolescentes13_17) +
        (SELECT IFNULL(SUM(Cantidad_Mujeres), 0) FROM Atendidos_Niños0_12)
    );
END;
//
DELIMITER ;

		-- Trigger para sumar los datos por genero de discapacitados atendidos
DELIMITER //
CREATE TRIGGER Totales_Discapacitados_Atendidos
AFTER INSERT ON Atendidos_AdultosM_60
FOR EACH ROW
BEGIN
    UPDATE Atendidos_Discapacitados_Totales_Genero
    SET Totales_Hombres = (
        (SELECT IFNULL(SUM(Discapacitados_Hombres), 0) FROM Atendidos_AdultosM_60) +
        (SELECT IFNULL(SUM(Discapacitados_Hombres), 0) FROM Atendidos_Adultos30_59) +
		(SELECT IFNULL(SUM(Discapacitados_Hombres), 0) FROM Atendidos_AdultosJo_18_29) +
        (SELECT IFNULL(SUM(Discapacitados_Hombres), 0) FROM Atendidos_Adolescentes13_17) +
        (SELECT IFNULL(SUM(Discapacitados_Hombres), 0) FROM Atendidos_Niños0_12)
    ),
    Totales_Mujeres = (
        (SELECT IFNULL(SUM(Discapacitados_Mujeres), 0) FROM Atendidos_AdultosM_60) +
        (SELECT IFNULL(SUM(Discapacitados_Mujeres), 0) FROM VAtendidos_Adultos30_59) +
        (SELECT IFNULL(SUM(Discapacitados_Mujeres), 0) FROM Atendidos_AdultosJo_18_29) +
        (SELECT IFNULL(SUM(Discapacitados_Mujeres), 0) FROM Atendidos_Adolescentes13_17) +
        (SELECT IFNULL(SUM(Discapacitados_Mujeres), 0) FROM Atendidos_Niños0_12)
    );
END;
//
DELIMITER ;

		-- Trigger para sumar los datos de la tabla de totales por genero
DELIMITER //
CREATE TRIGGER actualizar_suma_totales_atendidos
AFTER UPDATE ON Atendidos_Totales_Genero
FOR EACH ROW
BEGIN
    UPDATE Atendidos_Totales
    SET Total_General = NEW.Totales_Hombres + NEW.Totales_Mujeres;
END;
//
DELIMITER ;

-- Nivel Academico
CREATE TABLE Nivel_Academico(
Preescolar INT NULL,
Primaria INT NULL,
Secundaria INT NULL,
Bachillerato_Preparatoria INT NULL,
Licenciatura INT NULL,
Posgrado INT NULL
);

-- Ocupacion
CREATE TABLE Ocupacion(
Hogar INT NULL,
Estudiante INT NULL,
Empleado_Trabajador INT NULL,
Desocupado INT NULL
);

-- Materiales Utilizados
CREATE TABLE Mats_Utilizados(
Coleccion_General_000_900 INT NULL,
Coleccion_Consulta_C000_C900 INT NULL,
Coleccion_Infantil_IC000_IC900 INT NULL
);

-- Materiales de servicios complementarios (Solo en algunas bibliotecas)
CREATE TABLE Servicios_Completarios(
Publicaciones_Periodicas INT NULL,
Audiovisual INT NULL,
Ludoteca INT NULL,
Braille INT NULL,
Coleccion_Estatal INT NULL,
Coleccion_Espacial INT NULL, 
Otra VARCHAR(200) NULL
);

-- Servicio de prestamo a domicilio
CREATE TABLE Prestamos_Domicilio(
Credenciales_Expedidas INT NULL,
Libros_Domicilio INT NULL
);

-- Fomento al habito de la lectura
	-- Adultos mayores de 60 años
CREATE TABLE Fomento_AdultosM_60(
Actividades INT NULL,
Cantidad_Hombres INT NULL,
Cantidad_Mujeres INT NULL
);


	-- Adultos entre 30 y 59 años
CREATE TABLE Fomento_Adultos30_59(
Actividades INT NULL,
Cantidad_Hombres INT NULL,
Cantidad_Mujeres INT NULL
);

	-- Adultos Jovenes entre 18 y 29 años
CREATE TABLE Fomento_AdultosJo_18_29(
Actividades INT NULL,
Cantidad_Hombres INT NULL,
Cantidad_Mujeres INT NULL
);

	-- Adolescentes entre 13 y 17 años
CREATE TABLE Fomento_Adolescentes13_17(
Actividades INT NULL,
Cantidad_Hombres INT NULL,
Cantidad_Mujeres INT NULL
);

	-- Niños entre 0 y 12 años
CREATE TABLE Fomento_Niños0_12(
Actividades INT NULL,
Cantidad_Hombres INT NULL,
Cantidad_Mujeres INT NULL
);

	-- Totales de Hombres y Mujeres
CREATE TABLE Fomento_Totales(
Total_Hombres INT NULL,
Total_Mujeres INT NULL
);

		-- Trigger para sumar los totales dependiendo del genero
DELIMITER //
CREATE TRIGGER actualizar_totales
AFTER INSERT ON Fomento_AdultosM_60
FOR EACH ROW
BEGIN
    UPDATE Fomento_Totales
    SET Totales_Hombres = (
        (SELECT IFNULL(SUM(Cantidad_Hombres), 0) FROM Fomento_AdultosM_60) +
        (SELECT IFNULL(SUM(Cantidad_Hombres), 0) FROM Fomento_Adultos30_59) +
		(SELECT IFNULL(SUM(Cantidad_Hombres), 0) FROM Fomento_AdultosJo_18_29) +
        (SELECT IFNULL(SUM(Cantidad_Hombres), 0) FROM Fomento_Adolescentes13_17) +
        (SELECT IFNULL(SUM(Cantidad_Hombres), 0) FROM Fomento_Niños0_12)
    ),
    Totales_Mujeres = (
        (SELECT IFNULL(SUM(Cantidad_Mujeres), 0) FROM Fomento_AdultosM_60) +
        (SELECT IFNULL(SUM(Cantidad_Mujeres), 0) FROM Fomento_Adultos30_59) +
        (SELECT IFNULL(SUM(Cantidad_Mujeres), 0) FROM Fomento_AdultosJo_18_29) +
        (SELECT IFNULL(SUM(Cantidad_Mujeres), 0) FROM Fomento_Adolescentes13_17) +
        (SELECT IFNULL(SUM(Cantidad_Mujeres), 0) FROM Fomento_Niños0_12)
    );
END;
//
DELIMITER ;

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
CREATE TRIGGER actualizar_totales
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
    SET Total_General = NEW.Totales_Hombres + NEW.Totales_Mujeres;
END;
//
DELIMITER ;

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
CREATE TRIGGER actualizar_totales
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
