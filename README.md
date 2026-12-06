# C# Calculator -- Unit Testing and Debugging

## 1. Project Description

This project is a simple C# Calculator application developed for the
Week 3 task, **Unit Testing and Debugging of C# Application**. It
contains methods for addition, subtraction, multiplication, and
division. The project uses the MSTest framework to check that the
methods return the expected results and handle important edge cases
correctly.

## 2. Objectives

-   Develop a small, self-contained C# module.
-   Write unit tests for the calculator methods.
-   Test normal inputs and edge cases.
-   Identify and handle errors through debugging.
-   Document the project setup and testing process.

## 3. Technologies Used

-   **Programming language:** C#
-   **Platform:** .NET
-   **Testing framework:** MSTest
-   **IDE:** Visual Studio or Visual Studio Code
-   **Version control:** Git and GitHub (if used)

## 4. Project Structure

``` text
Week3UnitTesting/
├── Week3UnitTesting/
│   ├── Calculator.cs
│   └── Week3UnitTesting.csproj
├── Week3UnitTesting.Tests/
│   ├── CalculatorTests.cs
│   └── Week3UnitTesting.Tests.csproj
└── README.md
```

The main project contains `Calculator.cs`. The test project contains
`CalculatorTests.cs` and a reference to the main project.

## 5. Calculator Features

-   Addition of two numbers.
-   Subtraction of two numbers.
-   Multiplication of two numbers.
-   Division of two numbers.
-   Division-by-zero handling using `DivideByZeroException`.

## 6. Unit Test Cases

The MSTest suite includes the following examples:

  Test case                            Example input        Expected result
  ------------------------------------ -------------------- -------------------------
  Addition                             `Add(10, 5)`         `15`
  Addition with a negative number      `Add(-8, 5)`         `-3`
  Subtraction                          `Subtract(10, 4)`    `6`
  Multiplication by zero               `Multiply(12, 0)`    `0`
  Multiplication of negative numbers   `Multiply(-4, -5)`   `20`
  Division                             `Divide(20, 5)`      `4`
  Decimal division                     `Divide(5, 2)`       `2.5`
  Division by zero                     `Divide(10, 0)`      `DivideByZeroException`

## 7. Setup Instructions

1.  Install the .NET SDK.

2.  Open a terminal in the folder where you want to create the project.

3.  Create the class library:

    ``` bash
    dotnet new classlib -n Week3UnitTesting
    ```

4.  Create the MSTest project:

    ``` bash
    dotnet new mstest -n Week3UnitTesting.Tests
    ```

5.  Add a project reference from the test project to the class library:

    ``` bash
    dotnet add Week3UnitTesting.Tests reference Week3UnitTesting
    ```

6.  Add the `Calculator` class to the class library and the
    `CalculatorTests` class to the test project.

7.  Ensure the test project has the required MSTest packages and project
    reference.

## 8. Running the Tests

Run the following command from the test project directory:

``` bash
dotnet test
```

The command builds the projects and runs the unit tests. Review the
terminal output to see which tests passed or failed.

**Expected result:** When the project is configured correctly and the
code behaves as described, all eight test cases should pass. The actual
result must be confirmed by running the tests locally.

## 9. Debugging Notes

An important edge case is attempting to divide a number by zero. The
`Divide` method checks whether the divisor is zero before performing the
calculation. If it is zero, the method throws a `DivideByZeroException`
with an explanatory message.

The decimal division test uses a small comparison tolerance to account
for possible floating-point precision differences.

## 10. Author

**Student:** Khushi Chakraborty\
**Department:** Computer Science and Technology\
**Task:** Week 3 -- Unit Testing and Debugging of C# Application
