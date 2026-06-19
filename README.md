# Playwright C# Automation Framework

## Overview

This project is a UI automation framework built using **Playwright**, **C#**, **.NET 10**, and **NUnit**.

The framework follows the **Page Object Model (POM)** design pattern and is structured to be scalable, maintainable, and easy to extend as additional automated test scenarios are added.

The project was created as a learning exercise to transition from Selenium-based automation to Playwright while implementing industry-standard framework practices.

---

## Tech Stack

* C#
* .NET 10
* Playwright
* NUnit
* Allure Reporting
* Serilog
* JSON Configuration
* Page Object Model (POM)

---

## Framework Features

### Test Execution

* NUnit test framework
* Asynchronous Playwright tests
* Parallel-ready framework structure

### Browser Support

* Chromium
* Firefox
* WebKit

### Logging

* Serilog integration
* Console logging
* File logging

### Reporting

* Allure reporting support
* Screenshot capture on test failure

### Configuration Management

* Environment settings stored in `appsettings.json`
* Test data stored in `testdata.json`

---

## Project Structure

```text
PlaywrightCSharpFramework
│
├── Config
│   ├── FrameworkSettings.cs
│   ├── SettingsLoader.cs
│   ├── TestData.cs
│   └── TestDataManager.cs
│
├── Core
│   ├── BaseTest.cs
│   └── PlaywrightManager.cs
│
├── Pages
│   ├── LoginPage.cs
│   └── InventoryPage.cs
│
├── Tests
│   └── LoginTests.cs
│
├── Utilities
│   └── Logging
│
├── appsettings.json
├── testdata.json
└── PlaywrightCSharpFramework.csproj
```

---

## Framework Architecture

The framework follows a layered design:

```text
Tests
  ↓
Page Objects
  ↓
Playwright
  ↓
Browser
```

### Tests

Contain business scenarios and assertions.

### Page Objects

Contain locators and page interactions.

### Configuration

Loads framework settings and test data from JSON files.

### Core

Manages browser lifecycle and test setup/teardown.

---

## Configuration

### appsettings.json

Used for framework configuration:

```json
{
  "Browser": "chromium",
  "Headless": false,
  "BaseUrl": "https://www.saucedemo.com"
}
```

### testdata.json

Used for test data:

```json
{
  "TestData": {
    "ValidUser": {},
    "InvalidUser": {},
    "LockedOutUser": {}
  }
}
```

---

## Running Tests

Restore dependencies:

```bash
dotnet restore
```

Build the project:

```bash
dotnet build
```

Execute all tests:

```bash
dotnet test
```

---

## Current Test Coverage

### Authentication

#### Valid Login

Verifies that:

* A valid user can successfully log in
* The inventory page loads correctly

#### Invalid Username

Verifies that:

* Login fails when an invalid username is provided
* An error message is displayed
* The inventory page is not loaded

#### Invalid Password

Verifies that:

* Login fails when an invalid password is provided
* An error message is displayed
* The inventory page is not loaded

---

## Error Handling

On test failure:

* A screenshot is automatically captured
* The failure is logged through Serilog
* The screenshot is stored in the artifacts folder

---

## Learning Objectives

This project demonstrates:

* Playwright fundamentals
* Page Object Model implementation
* Test data management
* Configuration management
* Logging
* Reporting
* Browser lifecycle management
* Automated UI testing best practices

---

## Future Enhancements

Planned improvements include:

* Additional authentication scenarios
* Cart functionality tests
* Checkout workflow tests
* Data-driven testing
* CI/CD pipeline integration
* Cross-browser execution
* Enhanced reporting
* API test integration

---

## Author

Created as a Playwright automation framework learning project using C# and .NET.
