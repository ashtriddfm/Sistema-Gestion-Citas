# Sistema-Gestion-Citas
Aplicación de escritorio desarrollada en **C# (.NET / Windows Forms)** con **arquitectura en cuatro capas** y persistencia en **Microsoft SQL Server** (`GestionCitas`) para administrar pacientes, especialistas y citas médicas.

## Arquitectura del proyecto
- **CapaEntidades:** Clases de dominio (`Usuario`, `Paciente`, `Especialista`, `Cita`).
- **CapaDatos:** Conexión a base de datos (`ConexionDB`) y acceso mediante ADO.NET con consultas parametrizadas (`UsuarioDAL`, `PacienteDAL`, `EspecialistaDAL`, `CitaDAL`).
- **CapaNegocio:** Validaciones y reglas de negocio (`UsuarioBLL`, `PacienteBLL`, `EspecialistaBLL`, `CitaBLL`).
- **CapaPresentacion:** Formularios de interfaz gráfica (`FrmLogin`, `FrmPrincipal`, `FrmPacientes`, `FrmEspecialistas`, `FrmCitas`).

## Seguridad y buenas prácticas
- Hash **SHA-256** para el tratamiento de contraseñas de usuarios.
- Consultas SQL parametrizadas para prevenir inyección SQL.
- Borrado lógico (`Activo = 0`) en entidades maestras (`Pacientes` y `Especialistas`) para mantener la integridad del historial de citas.

## Instalación y ejecución
1. Clonar o descargar el repositorio desde `https://github.com/ashtriddfm/Sistema-Gestion-Citas`.
2. En **SQL Server Management Studio (SSMS)**, crear o ejecutar el script de la base de datos **`GestionCitas`** con las tablas `Usuarios`, `Pacientes`, `Especialistas` y `Citas`, y asegurar un usuario activo para pruebas.
3. Revisar en `ConexionDB.cs` que el servidor/instancia y el nombre de la base de datos (`GestionCitas`) coincidan con el entorno local.
4. Abrir la solución o el proyecto en **Microsoft Visual Studio**, compilar y ejecutar.
5. Iniciar sesión en `FrmLogin` y utilizar los módulos desde `FrmPrincipal`.
