# Préstamos de Biblioteca

## 1. Datos del Estudiante y Asignatura

* Nombre: Pedro Yunior Edubique Hernández
* Matrícula: [2025-1422]
* Asignatura: Programación Básica
* Evaluación: Examen Final (Caso 3)
* Profesor: Gamalier Reyes del Carmen

## 2. Descripción del Programa

Aplicación de escritorio en C# (Windows Forms) que registra el préstamo de un libro y cobra la mora si se entrega tarde. Usa `DateTimePicker`, `ErrorProvider` y `MessageBox` en un solo formulario (`frmPrestamos`).

## 3. Datos de Entrada

Estudiante (`txtEstudiante`), código del libro (`txtCodigo`) y título (`txtTitulo`).
Fecha del préstamo (`dtpPrestamo`) y días de préstamo, de 1 a 15 (`txtDias`).
 Fecha de devolución (`dtpDevolucion`).

## 4. Proceso

1. Validación con `ErrorProvider`: estudiante sin números ni símbolos, código de 4 dígitos, título no vacío, días entre 1 y 15 y devolución no anterior al préstamo.
2. `Fecha Límite = Fecha del Préstamo + Días`
3. `Días de Retraso = Fecha de Devolución - Fecha Límite`
4. `Mora = Días de Retraso × RD$ 25.00`, que se suma al acumulador `totalMora`.
5. Mensajes: Error (campos inválidos), Warning (devolver sin préstamo o con retraso), Question (confirmar devolución y salir) e Information (retraso y mora).

## 5. Salida

* Fecha límite (`lblFechaLimite`).
* Días de retraso y mora a pagar en RD$ (`lblResultado`).
* Botones: `btnPrestar` bloquea los datos, `btnDevolver` calcula y los desbloquea, `btnSalir` cierra con confirmación.

## 6. Capturas de Pantalla del Programa en Ejecución

<img width="448" height="193" alt="image" src="https://github.com/user-attachments/assets/116fda68-ad0d-40d7-abfd-2a4d8efa314d" />

<img width="446" height="194" alt="image" src="https://github.com/user-attachments/assets/29477d67-964b-4fa6-8b97-200c5b56f4a7" />

<img width="450" height="197" alt="image" src="https://github.com/user-attachments/assets/1ea770a6-9f4c-449e-8ad9-eeca77c06c34" />

<img width="452" height="206" alt="image" src="https://github.com/user-attachments/assets/4d81f775-8363-4b6b-80ac-eceb5a137788" />




