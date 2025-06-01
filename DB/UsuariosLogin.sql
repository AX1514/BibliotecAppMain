CREATE TABLE usuarios (
	id_usuario int auto_increment primary key,
    usuario varchar(100) not null,
    contrasena varchar(50) not null
);

SELECT * FROM usuarios;

-- SOLUCIÓN AL ERROR DE DB
ALTER USER 'root'@'localhost' IDENTIFIED BY '12345';
FLUSH PRIVILEGES;