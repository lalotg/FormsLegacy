# FormsLegacy

Prueba técnica para tecnología **Legacy** (Windows Forms con .NET 10).

## Ejercicio 1

Llenar el DataGrid con **10 números aleatorios** y mostrar en los cuadros de texto:

- Número **mayor**
- Número **menor**
- **Suma total** de todos los números
- **Número repetido** (si lo hay)

## Ejercicio 2

Usando la conexión a la base de datos actual, en el DataGrid (que se encuentra vacío) mostrar una **boleta de calificaciones**:

- **Filas:** materias y calificaciones
- **Columnas:** periodos (1 al 4)

## Base de datos

Base de datos SQLite (`Alumnos.db`) creada al iniciar la aplicación, con 3 tablas:

- **Alumnos**: Id, Nombre, Apellido, FechaNacimiento, Email
- **Materias**: Id, Nombre, Codigo, Descripcion
- **Calificaciones**: Id, AlumnoId, MateriaId, Nota, Periodo, Fecha
