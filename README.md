# Library Management System (.NET)

## Overview

This project is a simple Library Management System developed as part of the Wipro NGA .NET coding assignment. It demonstrates core object-oriented programming concepts, basic system design, and unit testing using MSTest.

The system allows users to manage books and borrowers, and supports operations such as adding books, registering borrowers, borrowing and returning books, and viewing records.

---

## Project Structure

LibraryManagementSystem

│

├── LibraryManagementSystem.Core

│   ├── Book.cs

│   ├── Borrower.cs

│   └── Library.cs

│

└── LibraryManagementSystem.Tests

└── LibraryTests.cs

---

## Features

* Add new books with title, author, and ISBN
* Register borrowers with name and library card number
* Borrow books and associate them with borrowers
* Return borrowed books and update availability
* View list of books with status (available/borrowed)
* View list of borrowers and their borrowed books
* Unit testing using MSTest

---

## Technologies Used

* .NET (C#)
* MSTest Framework
* Visual Studio

---

## Class Design

### Book

Properties:

* Title
* Author
* ISBN
* IsBorrowed

Methods:

* Borrow()
* Return()

---

### Borrower

Properties:

* Name
* LibraryCardNumber
* BorrowedBooks (List of Book)

Methods:

* BorrowBook(Book book)
* ReturnBook(Book book)

---

### Library

Properties:

* Books (List of Book)
* Borrowers (List of Borrower)

Methods:

* AddBook(Book book)
* RegisterBorrower(Borrower borrower)
* BorrowBook(string isbn, string libraryCardNumber)
* ReturnBook(string isbn, string libraryCardNumber)
* ViewBooks()
* ViewBorrowers()

---

## Unit Tests

The project includes unit tests for the following scenarios:

* Adding a book
* Registering a borrower
* Borrowing a book
* Returning a book
* Viewing books and borrowers

All tests are implemented using MSTest and can be executed via Test Explorer in Visual Studio.

---

## How to Run

1. Open the solution in Visual Studio
2. Build the solution (Ctrl + Shift + B)
3. Open Test Explorer
4. Run all tests
5. Verify that all tests pass successfully

---

## Expected Outcome

* Books can be added and stored correctly
* Borrowers can be registered successfully
* Borrowing updates book status and borrower records
* Returning updates availability and removes book from borrower
* All unit tests pass

