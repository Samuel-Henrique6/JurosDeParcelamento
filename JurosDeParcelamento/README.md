# Installment Payment System

This is a C# Console Application designed to process service contracts and generate a payment schedule. The project focus is on **clean architecture**, **interfaces**, and **dependency injection**.



## 🚀 Features

* **Contract Processing:** Takes a contract with a total value and start date.
* **Automatic Installment Generation:** Calculates monthly due dates and values.
* **Service-Oriented Design:** Business logic is encapsulated in services rather than the main program.
* **Dependency Injection:** Uses `Microsoft.Extensions.DependencyInjection` to manage service lifetimes and decoupling.

---

## 🛠️ Technologies Used

* **Language:** C#
* **Platform:** .NET (Console Application)
* **Dependency Management:** `Microsoft.Extensions.DependencyInjection`

---

## 📁 Project Structure

* `Entities/`: Data models (`Contract` and `Installment`).
* `Services/`: Implementation of the business logic for interest and contract processing.
* `Services/Interfaces/`: Definition of service contracts to enable loose coupling.

---

## 🔧 How to Run

1.  **Clone the repository:**
    ```bash
    git clone [https://github.com/your-username/installment-payment-system.git](https://github.com/your-username/installment-payment-system.git)
    ```

2.  **Restore dependencies:**
    ```bash
    dotnet restore
    ```

3.  **Run the application:**
    ```bash
    dotnet run
    ```

---

## 📝 Business Logic Example

The system collects input from the user and uses an injected service to process the installments.

**Sample Input:**
* **Contract Number:** `123`
* **Total Value:** `600.00`
* **Installments:** `3`

**Expected Console Output:**
```text
Enter contract data
Number: 123
Date (dd/MM/yyyy): 14/01/2026
Contract value: 600.00
Enter number of installments: 3

Installments:
14/02/2026 - $206.00
14/03/2026 - $212.00
14/04/2026 - $218.00