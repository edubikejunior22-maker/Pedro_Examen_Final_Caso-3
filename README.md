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

<img width="448" height="191" alt="image" src="https://github.com/user-attachments/assets/0d8d8f05-8574-4148-929a-64379492f345" />

<img width="448" height="191" alt="image" src="https://github.com/user-attachments/assets/319d254e-87d2-4fd1-9c99-ada44401fb36" />

<img width="449" height="191" alt="image" src="https://github.com/user-attachments/assets/d96a7002-6390-4866-af97-da6a7ddc375c" />

<img width="447" height="193" alt="image" src="https://github.com/user-attachments/assets/17369524-a638-4321-a295-eba4e947c399" />

<img width="446" height="191" alt="image" src="https://github.com/user-attachments/assets/f3539510-1769-4a38-8afd-deaffa9d38aa" />







