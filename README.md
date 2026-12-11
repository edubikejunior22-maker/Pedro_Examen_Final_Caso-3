# Préstamos de Biblioteca

## 1. Datos del Estudiante y Asignatura

* Nombre: Pedro Yunior Edubique Hernández
* Matrícula: [2025-1422]
* Asignatura: Programación Básica
* Evaluación: Examen Final (Caso 3)
* Profesor: Gamalier Reyes de Carmen

## 2. Descripción del Programa

Aplicación de escritorio en C# (Windows Forms) que registra el préstamo de un libro y cobra la mora si se entrega tarde.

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

<img width="448" height="193" alt="image" src="https://github.com/user-attachments/assets/5981971d-fdd0-498a-aa4d-959d703b93ba" />

<img width="447" height="190" alt="image" src="https://github.com/user-attachments/assets/fe075e01-f303-43b9-99ac-383c72336e52" />

<img width="447" height="189" alt="image" src="https://github.com/user-attachments/assets/ec6e4bf3-f728-480a-9005-8dc14c0f9c9e" />

<img width="450" height="193" alt="image" src="https://github.com/user-attachments/assets/0019ce85-1763-49b0-8c87-f8daf6d456a6" />

<img width="449" height="192" alt="image" src="https://github.com/user-attachments/assets/828ca646-1afd-4834-ba1b-b49b94ba5712" />












