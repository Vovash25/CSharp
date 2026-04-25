This set of projects demonstrates skills in developing desktop applications based on Windows Forms, working with Object-Oriented Programming (OOP), thread management, and creating reusable component libraries.

### 1. CustomLibrary — System Component Library
A class library created to simplify standard .NET tools.
* **CustomBackgroundWorker:** An extended version of `BackgroundWorker` that supports progress reporting and operation cancellation by default. Allows dynamically running functions via `Action`.
* **CustomTimer:** A wrapper around `System.Timers.Timer` that replaces complex event handlers with a simple `OnTick` event.

### 2. bgTimer_ — Multithreaded Interface
An application demonstrating the real-time operation of background processes and timers.
* **Timer:** Uses `CustomTimer` to perform periodic tasks (e.g., outputting a "Tick!" message).
* **Progress Tracking:** Simulates long-running work in a separate thread, smoothly updating the `ProgressBar` without blocking UI buttons on the form.
* **Structure:** Demonstrates interaction between the main program and an external DLL library (`CustomLibrary`).

### 3. MatrixMultiplicationApp — Computational System
A specialized .NET 5.0 application for handling large data arrays.
* **Matrix Generation:** Creates square matrices of a given size (up to 500x500) with random numbers.
* **Asynchronous Multiplication:** Performs a mathematically intensive matrix multiplication operation in the background.
* **Visualization:** The user sees the exact percentage of the operation's completion thanks to a `progressLabel` and `progressBar`.

### 4. Personal Data Manager — Data Management System
A classic CRUD application for personal information management.
* **Modeling:** Uses an internal `Person` class to store attributes (first name, last name, date of birth, gender).
* **Record Management:** Full data lifecycle — adding new people, editing existing ones, and removing them from the list.
* **UI Controls:** Works with `DateTimePicker` for dates and `ComboBox` for gender selection, ensuring input data validation.
