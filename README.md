# FoodHub – Restaurant Food Management System

A C# Windows Forms application for basic restaurant order and delivery workflows.

## Included components

- Login interface with Admin, Staff, and Rider credential slots.
- Dashboard, customer search, new order, rider assignment, and delivery return forms.
- SQL Server connectivity using Windows Integrated Security.

## Requirements

- Windows.
- Visual Studio with .NET Framework 4.7.2 targeting/developer pack.
- SQL Server and a database named `FoodHub` (or a configured database name).

## Local configuration

The repository contains no default login credentials. After extracting the project, double-click `Setup-Local-Login.bat` and enter local Admin, Staff, and Rider usernames/passwords when prompted. You can also enter your SQL Server and database names; pressing Enter uses `localhost` and `FoodHub`. Restart Visual Studio before running the app. The helper stores settings as Windows user environment variables and does not write them into project files. This client-side login is for demonstration only, not production-grade authentication.

## Database note

The supplied project archive did not contain the SQL Server database schema or a setup script. The database and required tables must therefore be available separately for the application to run successfully.
