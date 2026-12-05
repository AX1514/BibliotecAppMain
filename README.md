# BibliotecaApp — Sistema de Gestión y Reportes Operativos

Aplicación de escritorio desarrollada en **C# y .NET (Windows Forms)** con conexión a **MySQL**, orientada al registro operativo diario, control de asistencia, gestión de materiales, actividades culturales y generación de reportes mensuales en bibliotecas públicas.

<img width="692" height="388" alt="02-registro-visitas-materiales" src="https://github.com" />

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
  <img width="692" height="388" alt="01-inicio-sesion-registro" src="https://github.com" />

* **Registro de visitas y materiales:** Captura de asistencia diaria y préstamo o consulta de acervo bibliográfico.
  <br>
  <img width="692" height="388" alt="02-registro-visitas-materiales" src="https://github.com" />

* **Visitas guiadas:** Control y seguimiento de recorridos grupales e institucionales.
  <br>
  <img width="692" height="388" alt="03-visitas-guiadas" src="https://github.com" />

* **Servicios digitales y actividades artísticas:** Registro de uso de equipos de cómputo y asistencia a talleres culturales.
  <br>
  <img width="692" height="388" alt="04-servicios-digitales-actividades-artisticas" src="https://github.com" />

* **Reporte mensual:** Consolidación automática de métricas operativas para su consulta y exportación.
  <br>
  <img width="692" height="388" alt="05-reporte-mensual" src="https://github.com" />

---

## Persistencia en base de datos (MySQL)

Estructura relacional y almacenamiento de registros en `bibliotecaMain`:

| Esquema y tablas | Registro en `visitantes` | Registro en `reportes_mensuales` |
| :---: | :---: | :---: |
| <img width="221" height="301" alt="01-bd-tablas-bibliotecamain" src="https://github.com" /> | <img width="706" height="141" alt="02-bd-datos-visitantes" src="https://github.com" /> | <img width="855" height="133" alt="03-bd-datos-reporte-mensual" src="https://github.com" /> |

---

## Instalación y ejecución

1. **Clonar el repositorio:**
   ```bash
   git clone https://github.com
   ```
2. **Configurar la base de datos:** Importar el esquema en MySQL bajo el nombre `bibliotecaMain` y ajustar la cadena de conexión en la capa `AccessData`.
3. **Compilar y ejecutar:** Abrir la solución (`.sln`) en Visual Studio y ejecutar el proyecto.
