<h1 align="center">PeopleSphere</h1>

<p align="center">
  <img src="https://img.shields.io/badge/version-0.7.0-1B031D?style=flat-square" alt="version">
  <img src="https://img.shields.io/badge/status-complete-1A7F37?style=flat-square" alt="status">
  <img src="https://img.shields.io/badge/VB.NET-Windows_Forms-512BD4?style=flat-square&logo=dotnet&logoColor=white" alt="VB.NET">
  <img src="https://img.shields.io/badge/.NET_Framework-4.8.1-512BD4?style=flat-square&logo=dotnet&logoColor=white" alt=".NET Framework">
  <img src="https://img.shields.io/badge/MySQL-XAMPP-4479A1?style=flat-square&logo=mysql&logoColor=white" alt="MySQL">
</p>

<p align="center">
  <b>Download v0.7.0:</b>
  <a href="https://github.com/nncast/vb.net-employee-management/releases/download/v0.7.0/EmployeeManagementSystem-v0.7.0-Windows.zip">Windows (.zip)</a> ·
  <a href="https://github.com/nncast/vb.net-employee-management/archive/refs/tags/v0.7.0.zip">Source (.zip)</a> |
  <a href="https://github.com/nncast/vb.net-employee-management/releases">All releases</a>
</p>

**PeopleSphere** is a desktop-based employee management system built with **VB.NET** for managing employee records, attendance, department assignments, and payroll.
The system supports role-based access for admins and employees, providing a centralized platform for day-to-day HR operations.

> **Current version: v0.7.0**. New fields and buttons that explain missing and wrong values right under the field. See [Releases](https://github.com/nncast/vb.net-employee-management/releases) for what changed in each version.

<p align="center">
  <img src="assets/screenshots/login.png" width="400" alt="The login window"/>
  <img src="assets/screenshots/home.png" width="400" alt="Admin dashboard"/>
  <img src="assets/screenshots/employees.png" width="400" alt="Employee list"/>
  <img src="assets/screenshots/attendance.png" width="400" alt="Attendance history"/>
  <img src="assets/screenshots/dialog-employee.png" width="400" alt="The new employee dialog"/>
</p>

## Features

**Admin Functions**
- Manage employee records and department assignments
- Track daily attendance and leave status
- Automate attendance for employees on leave
- Generate and manage payroll
- View system-wide attendance and employee status
- Admin and employee dashboards that can be resized and maximised, with the lists taking the extra room
- Sidebar grouped into sections with icons, marking the section you have open
- Activity log of every save, edit and delete, with the employee who did it
- Add and edit in a dialog window: New, Update and a double-click on the list all open the same form
- Missing and wrong values are explained right under their field, and what you typed stays

**Employee Functions**
- Secure login (salted password hashes) and password change
- View personal attendance records
- Submit leave requests (optional)
- View department and payroll details (optional)

## Development environment

| Category | Details |
| --- | --- |
| Language | Visual Basic .NET |
| UI | Windows Forms, with [Sash.UI](https://github.com/nncast/sash/tree/main/ui) fields and buttons |
| Framework | .NET Framework 4.8.1 |
| Database | MySQL / MariaDB (XAMPP or WAMP) — database `dbemployee` |
| Driver | MySql.Data (MySQL Connector/NET) |
| IDE | Visual Studio 2012 or later |

## Requirements

| Tool | Download |
| --- | --- |
| Visual Studio 2012 or later | [visualstudio.microsoft.com](https://visualstudio.microsoft.com/downloads/) |
| .NET Framework 4.8.1 or later | [dotnet.microsoft.com](https://dotnet.microsoft.com/en-us/download/dotnet-framework/net481) |
| XAMPP or WAMP (for MySQL) | [XAMPP](https://www.apachefriends.org/index.html) · [WAMP](https://www.wampserver.com/en/) |
| SQLYog or any MySQL client | [SQLYog](https://github.com/webyog/sqlyog-community/wiki/Downloads) |
| MySQL .NET Connector (`MySql.Data.dll`) | Included in `lib/` (from [Connector/NET](https://dev.mysql.com/downloads/connector/net/)) |
| Sash.UI (`Sash.UI.dll`) | Included in `lib/` (from [Sash](https://github.com/nncast/sash/releases)) |

## Setup and run instructions

**Windows build (no Visual Studio needed)**

1. Download [`EmployeeManagementSystem-v0.7.0-Windows.zip`](https://github.com/nncast/vb.net-employee-management/releases/download/v0.7.0/EmployeeManagementSystem-v0.7.0-Windows.zip) from the [v0.7.0 release](https://github.com/nncast/vb.net-employee-management/releases/tag/v0.7.0) and extract it.
2. Start MySQL (XAMPP, WAMP, or another server) and import `database/dbemployee.sql` from the extracted folder.
3. If your MySQL server, port, user or password differ from `localhost:3306` / `root` / no password, open `EmployeeManagementSystem.exe.config` in Notepad and edit the `EmployeeDb` connection string.
4. Run `EmployeeManagementSystem.exe`.

**From source**

1. Clone the repository, or download the [source .zip](https://github.com/nncast/vb.net-employee-management/archive/refs/tags/v0.7.0.zip).
   ```bash
   git clone https://github.com/nncast/vb.net-employee-management.git
   ```
2. Start MySQL using XAMPP, WAMP, or another server stack.
3. Import `database/dbemployee.sql` with SQLYog or another MySQL client, or from the CLI:
   ```bash
   mysql -u root -p < database/dbemployee.sql
   ```
4. Open `EmployeeManagementSystem/EmployeeManagementSystem.sln` in Visual Studio.
5. If your MySQL settings differ from the defaults, edit the `EmployeeDb` connection string in `EmployeeManagementSystem/EmployeeManagementSystem/App.config`. `MySql.Data.dll` ships in the repository's `lib` folder, so nothing else needs to be installed for the reference.
6. Build and run the project.

Sign in with `admin` / `admin123`, then change that password: open **Employee**, double-click the admin account, click **Update**, type a new password (at least 8 characters) and save. New employees get a random temporary password that is shown once when the account is created; employees change it themselves under **Profile**. Passwords are stored as salted hashes.

**Upgrading from v0.1.0?** Your existing database works as it is: each plain-text password is replaced by a hash the next time that user signs in.

## Developers

See [AUTHORS.md](AUTHORS.md). To contribute, read [CONTRIBUTING.md](CONTRIBUTING.md); to report a vulnerability, see [SECURITY.md](SECURITY.md).

---

*PeopleSphere · Employee Management System · 2025 · VB.NET · Windows Forms · .NET Framework 4.8.1 · MySQL*
