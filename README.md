# BibliotecaApp — Sistema de Gestión y Reportes Operativos

Aplicación de escritorio en C# y .NET (Windows Forms) diseñada para el registro operativo diario, control de asistencia, materiales, actividades culturales y generación de reportes mensuales en bibliotecas públicas, conectada a MySQL.

<img width="692" height="388" alt="02-registro-visitas-materiales" src="https://github.com/user-attachments/assets/7ddee345-c554-4adc-adff-221b32cd23cc" />

---

## Stack tecnológico

* **Lenguaje y UI:** C#, .NET (Windows Forms)
* **Base de datos:** MySQL (`bibliotecaMain`)
* **Arquitectura y acceso a datos:** Organización por capas (`Views`, `Controllers`, `Models`, `AccessData`) y consultas parametrizadas con `MySql.Data`
* **Control de versiones:** Git y GitHub

---

## Flujos en acción

Para que puedas revisar el funcionamiento por módulo sin perder tiempo:

* **Inicio de sesión y registro:**
  <br>
  <img width="692" height="388" alt="01-inicio-sesion-registro" src="https://github.com/user-attachments/assets/0df46188-5ddf-4881-89ff-c3ccc5c66711" />

* **Registro de visitas y materiales:**
  <br>
  <img width="692" height="388" alt="02-registro-visitas-materiales" src="https://github.com/user-attachments/assets/7ddee345-c554-4adc-adff-221b32cd23cc" />

* **Visitas guiadas:**
  <br>
  <img width="692" height="388" alt="03-visitas-guiadas" src="https://github.com/user-attachments/assets/53f9540e-e3f9-46c7-b8bd-4f4f173a3e2d" />

* **Servicios digitales y actividades artísticas:**
  <br>
  <img width="692" height="388" alt="04-servicios-digitales-actividades-artisticas" src="https://github.com/user-attachments/assets/4192103d-b471-4307-a2b4-29ee1e64fcc1" />

* **Reporte mensual:**
  <br>
  <img width="692" height="388" alt="05-reporte-mensual" src="https://github.com/user-attachments/assets/010243ae-6f8a-4bb1-a986-750b558f1e4d" />

### Persistencia en base de datos (MySQL)

| Esquema y tablas | Registro en `visitantes` | Registro en `reportes_mensuales` |
| :---: | :---: | :---: |
| <img width="221" height="301" alt="01-bd-tablas-bibliotecamain" src="https://github.com/user-attachments/assets/1c868de1-4a1d-4115-87cb-be9b6c85104e" /> | <img width="706" height="141" alt="02-bd-datos-visitantes" src="https://github.com/user-attachments/assets/21e9194f-9fc2-45d6-8b56-37ba6d2de92d" /> | <img width="855" height="133" alt="03-bd-datos-reporte-mensual" src="https://github.com/user-attachments/assets/d744ff5a-a1fd-4e22-968f-0f8f4442e10c" /> |

---

## Cómo correrlo localmente

1. **Clona el repositorio:**
   ```bash
   git clone https://github.com/4ndre4G/BibliotecAppMain.git
   ```
