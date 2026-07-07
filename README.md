# 🗼 Tower Management System

A simple **C# Console Application** for managing telecommunication towers. This project demonstrates the fundamentals of object-oriented programming, file handling, JSON serialization, CRUD operations, searching, editing, and data persistence using C#.

---

## 📖 Overview

The Tower Management System allows users to manage tower records from a console interface. All tower information is stored in a JSON file, ensuring that data is preserved even after the application is closed.

This project was built as a learning exercise to strengthen C# programming fundamentals before moving on to desktop and web application development.

---

## ✨ Features

* ➕ Add new towers
* 📋 View all towers
* 🔍 Search towers by:

  * Name
  * Location
  * Status
* ✏️ Edit existing tower information
* ❌ Delete towers
* 📊 Display tower statistics
* 🕒 Automatically record tower creation date and time
* 💾 Save tower data to a JSON file
* 📂 Load saved tower data when the application starts
* 🔢 Automatically generate tower IDs
* 🔄 Renumber tower IDs after deletion
* ✅ Input validation for menu selections
* 🔎 Case-insensitive searching

---

## 🛠 Technologies Used

* C#
* .NET
* System.Text.Json
* File I/O
* Object-Oriented Programming (OOP)

---

## 📂 Project Structure

```text
TowerManagementSystem/
│
├── Program.cs
├── tower.json
└── README.md
```

---

## 🚀 Getting Started

### Prerequisites

* .NET SDK installed

Verify installation:

```bash
dotnet --version
```

### Clone the repository

```bash
git clone https://github.com/abdulsamadtaiwo648-dotcom/TowerSystem.git
```

### Navigate into the project

```bash
cd TowerSystem
```

```bash
cd TowerSystem
```

### Run the project

```bash
dotnet run
```

---

## 📸 Application Menu

```text
=====================================
      TOWER MANAGEMENT SYSTEM
=====================================

1. Add Tower
2. View Towers
3. Search Tower
4. Delete Tower
5. Edit Tower
6. Statistics
7. Exit
```

---

## 📊 Stored Tower Information

Each tower contains:

* ID
* Name
* Location
* Status
* Created Date & Time

Example:

```text
==================================
ID          : 1
Name        : MTN Tower
Location    : Ilorin
Status      : Active
Created At  : 07/07/2026 21:30:15
==================================
```

---

## 💡 Concepts Practiced

This project demonstrates:

* Classes and Objects
* Constructors
* Methods
* Lists (`List<T>`)
* Loops
* Conditional Statements
* File Handling
* JSON Serialization & Deserialization
* Input Validation
* Searching Collections
* CRUD Operations
* Data Persistence
* Console Application Design

---

## 🎯 Learning Objectives

The goal of this project is to practice C# fundamentals while building a practical console application. It serves as a stepping stone toward larger projects involving databases, desktop applications, and ASP.NET Core web applications.

---

## 🔮 Future Improvements

Planned enhancements include:

* Duplicate tower detection
* Status validation
* Tower report export
* Sorting towers
* Improved dashboard
* Advanced filtering
* Database integration with SQL Server
* ASP.NET Core web version
* Authentication and user roles

---

## 🤝 Contributing

Contributions, suggestions, and improvements are welcome. Feel free to fork the repository and submit a pull request.

---

## 📄 License

This project is open source and available under the MIT License.

---

## 👨‍💻 Author

**Abdulsamad Taiwo**

Aspiring Software Engineer passionate about learning C#, .NET, and building practical software projects.

If you found this project useful, consider giving it a ⭐ on GitHub.
