![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![MySQL](https://img.shields.io/badge/MySQL-4479A1?style=for-the-badge&logo=mysql&logoColor=white)
# BibliotecaApp — Sistema de Gestión y Reportes Operativos

Aplicación de escritorio desarrollada en **C# y .NET (Windows Forms)** con conexión a **MySQL**, orientada al registro operativo diario, control de asistencia, gestión de materiales, actividades culturales y generación de reportes mensuales en bibliotecas públicas.

<img width="692" height="388" alt="02-registro-visitas-materiales" src="https://github.com/user-attachments/assets/7ddee345-c554-4adc-adff-221b32cd23cc" />

---

## Stack tecnológico

* **Lenguaje y UI:** C#, .NET (Windows Forms)
* **Base de datos:** MySQL (`bibliotecaMain`)
* **Arquitectura y acceso a datos:** Organización por capas (`Views`, `Controllers`, `Models`, `AccessData`) y consultas parametrizadas con `MySql.Data`
* **Control de versiones:** Git y GitHub

---

## Características y flujos del sistema

* **Inicio de sesión y registro:** Validación de credenciales y alta de usuarios para el control de acceso al sistema.
  <br>
  <img width="692" height="388" alt="01-inicio-sesion-registro" src="https://github.com/user-attachments/assets/0df46188-5ddf-4881-89ff-c3ccc5c66711" />

* **Registro de visitas y materiales:** Captura de asistencia diaria y préstamo o consulta de acervo bibliográfico.
  <br>
  <img width="692" height="388" alt="02-registro-visitas-materiales" src="https://github.com/user-attachments/assets/7ddee345-c554-4adc-adff-221b32cd23cc" />

* **Visitas guiadas:** Control y seguimiento de recorridos grupales e institucionales.
  <br>
  <img width="692" height="388" alt="03-visitas-guiadas" src="https://github.com/user-attachments/assets/53f9540e-e3f9-46c7-b8bd-4f4f173a3e2d" />

* **Servicios digitales y actividades artísticas:** Registro de uso de equipos de cómputo y asistencia a talleres culturales.
  <br>
  <img width="692" height="388" alt="04-servicios-digitales-actividades-artisticas" src="https://github.com/user-attachments/assets/4192103d-b471-4307-a2b4-29ee1e64fcc1" />

* **Reporte mensual:** Consolidación automática de métricas operativas para su consulta y exportación.
  <br>
  <img width="692" height="388" alt="05-reporte-mensual" src="https://github.com/user-attachments/assets/010243ae-6f8a-4bb1-a986-750b558f1e4d" />

---

## Persistencia en base de datos (MySQL)

Estructura relacional y almacenamiento de registros en `bibliotecaMain`:

| Esquema y tablas | Registro en `visitantes` | Registro en `reportes_mensuales` |
| :---: | :---: | :---: |
| <img width="221" height="301" alt="01-bd-tablas-bibliotecamain" src="https://github.com/user-attachments/assets/1c868de1-4a1d-4115-87cb-be9b6c85104e" /> | <img width="706" height="141" alt="02-bd-datos-visitantes" src="https://github.com/user-attachments/assets/21e9194f-9fc2-45d6-8b56-37ba6d2de92d" /> | <img width="855" height="133" alt="03-bd-datos-reporte-mensual" src="https://github.com/user-attachments/assets/d744ff5a-a1fd-4e22-968f-0f8f4442e10c" /> |

---

## Instalación y ejecución

1. **Clonar el repositorio:**
   ```bash
   git clone https://github.com
   ```
2. **Configurar la base de datos:** Importar el esquema en MySQL bajo el nombre `bibliotecaMain` y ajustar la cadena de conexión en la capa `AccessData`.
3. **Compilar y ejecutar:** Abrir la solución (`.sln`) en Visual Studio y ejecutar el proyecto.
