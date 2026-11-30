# C# Fundamentals & Problem Solving Tasks

A C# console application containing a collection of foundational programming exercises covering control flow, loops, methods, method overloading, optional/named parameters, and basic algorithmic problem-solving.

---

## 📋 Table of Contents
- [Overview of Tasks](#-overview-of-tasks)
- [Bonus Challenges](#-bonus-challenges)
- [Prerequisites](#-prerequisites)
- [How to Run](#-how-to-run)

---

## 🧩 Overview of Tasks

| Task | Method(s) | Description |
| :--- | :--- | :--- |
| **Task 1: Grade Calculator** | `Task1()` | Takes a numeric score and prints the corresponding letter grade (`A`, `B`, `C`, or `Try again`) using conditional statements. |
| **Task 2: Day of the Week** | `Task2p1()`, `Task2p2()` | Maps a day number (`1–7`) to its day name and highlights weekends, implemented using both traditional `switch` statements and modern C# `switch` expressions. |
| **Task 3: Multiplication Table** | `Task3()` | Prompts the user for a number and prints its multiplication table from `1` to `12` using a `for` loop. |
| **Task 4: Sum Until Zero** | `Task4()` | Continuously reads integers, validates input with `int.TryParse`, and calculates the total sum and count of entered numbers until `0` is entered. |
| **Task 5: Student Names Filter** | `Task5()` | Iterates through an array of student names using `foreach`, demonstrating loop control with `continue` (skipping `"Sara"`) and `break` (stopping at `"Laila"`). |
| **Task 6: Helper Methods** | `IsEven()`, `Max()`, `PrintLine()` | Modular utility methods to check if a number is even/odd, find the maximum of two integers, and print underlined text. |
| **Task 7: Basic Calculator** | `Calculate()` | Performs basic arithmetic operations (`+`, `-`, `*`, `/`) on two numbers with zero-division handling. |
| **Task 8: Invoice Printer** | `PrintInvoice()` | Demonstrates **default/optional parameters** and **named arguments** to format and display customer invoices with tax calculations. |
| **Task 9: Area Calculator** | `Area(...)` | Demonstrates **method overloading** to compute the area of a circle (1 parameter), a rectangle (2 parameters), and a triangle using Heron's formula (3 parameters). |
| **Task 10: Debugging Practice** | `Sum(int max)` | Fixes off-by-one loop bounds (`i <= max`) and compound assignment (`+=`) bugs to accurately sum integers from `1` to `max`. |

---

## 🎯 Bonus Challenges

* **Bonus 1 — Guess the Number (`Guessnum()` & `ReadNumber()`):** Generates a random secret number between `1` and `100`, guides the user with `"Too High"` / `"Too Low"` hints, and tracks the total number of attempts.
* **Bonus 2 — FizzBuzz (`FizzBuzz()`):** Prints numbers from `1` to `100`, replacing multiples of 3 with `"Fizz"`, multiples of 5 with `"Buzz"`, and multiples of both with `"FizzBuzz"`.

---

## ⚙️ Prerequisites

* [.NET SDK](https://dotnet.microsoft.com/download) (or .NET Framework / Visual Studio)
* A C# IDE such as **Visual Studio** or **Visual Studio Code**

---

## 🚀 How to Run

1. **Clone the repository:**
   ```bash
   git clone [https://github.com/your-username/your-repo-name.git](https://github.com/your-username/your-repo-name.git)
   cd your-repo-name
