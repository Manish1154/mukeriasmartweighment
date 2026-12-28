# Weighing Application - Technical Documentation

## 1. Purpose and scope

This repository contains a Windows desktop application for cane weighment and
related factory/gate operations. The main executable is the `Weight` project
(`CaneDevelopment` namespace and folder). The UI is organized around Windows
Forms and communicates with SQL Server through shared library code.

This document describes the solution as represented by the checked-in source.
It is not a database deployment guide: production schema, stored procedures,
network setup, device settings, and operational procedures must be confirmed
with the deployment owner.

## 2. Solution and projects

The solution is `YaduGate.sln` and contains these projects:

| Project | Role indicated by source |
|---|---|
| `CaneDevelopment/Weight.csproj` | Main Windows Forms application and startup executable. |
| `VibrantLib/VibrantLib.csproj` | Shared application, data-access, domain, and reporting code. Includes an Entity Framework EDMX model. |
| `Vibrantdblib/Vibrantdblib.csproj` | Shared database/helper library, including SQL and SQLite utility classes. |
| `NFCcardreader/NFCcardreader.csproj` | NFC/smart-card reader integration. |
| `sql_san/sql_san/sql_san.csproj` | Shared utility/helper library referenced by the application and other projects. |
| `CloseError/CloseError.csproj` | Supporting executable/library project included in the solution; its operational role should be confirmed before changing or removing it. |

The application targets .NET Framework 4.5. The shared libraries target .NET
Framework 4.0. The solution contains x86, x64, and Any CPU configurations, but
the application has device/native dependencies; confirm the target platform
against the installed weighbridge, card-reader, printer, and vendor runtimes.

## 3. Runtime startup and login

1. `CaneDevelopment/Program.cs` starts the main `frmMain` Windows Form.
2. A named global mutex prevents a second application instance from starting.
3. During main-form initialization, the application reads the configured
   connection-string template and an adjacent `server.txt` file. The server
   file's entries are decrypted locally and used to construct the main
   connection string.
4. The login form (`CaneDevelopment/frmLogin.cs`) validates the user against
   the database, including active/validity and existing-login checks, and
   initializes shared session state in `VibrantLib.Classes.Constr`.
5. The main form builds the application workspace and menu. Menu visibility
   and access are affected by user actions/rights and configured settings.

Do not commit `server.txt`, credentials, production connection strings, or
machine-specific configuration. The checked-in `CaneDevelopment/App.Config`
contains deployment-oriented settings and must be treated as environment
configuration, not a template for publishing secrets.

## 4. Architecture

```text
Windows Forms UI (CaneDevelopment)
  ├─ Weighment entry, masters, enquiry, administration, reports, printing
  ├─ Calls shared business/data classes
  └─ Interacts with local peripherals and configured services
              │
              ▼
Shared application logic (VibrantLib)
  ├─ Classes/Weighment, Classes/Activity, Classes/Report, UserManagement
  ├─ Shared session/configuration state (Classes/Constr.cs)
  ├─ SQL Server helper (Classes/oracle/OracleDb.cs)
  └─ Entity Framework model (Model/canedb.edmx)
              │
              ▼
SQL Server database and deployment-specific services

Peripheral/support projects:
  NFCcardreader, Vibrantdblib, sql_san
```

The class named `OracleDb` is an application helper name: the inspected
implementation uses `System.Data.SqlClient` and SQL Server, not Oracle
connectivity.

The codebase uses both direct SQL access and Entity Framework. `Constr` holds
shared runtime values such as active connection strings, current user, unit,
and menu/action information. `OracleDb` provides common table, row, dataset,
and command operations. Query logging is enabled by application code in some
startup paths. Database schema changes and SQL assumptions must be validated
against the deployed database.

## 5. Functional areas

The following areas are represented in the UI and source. Availability can
depend on configuration, user rights, and the deployment:

### Weighment operations

- Token, gross, tare, and exit weighment.
- Separate centre and purchase flows.
- Purchase gross verification, cancellation, re-issuance, and reprinting.
- Manual-entry variants under `CaneDevelopment/Weighments/Manual`.
- Other-material/goods weighment and gate-pass flows under
  `CaneDevelopment/Weighments/Other`.
- Distillery-related weighment flows under `CaneDevelopment/Weighments/Dist`.
- Yard token and control-room functions.
- Weightment enquiry and pending-state screens.

Shared operational classes are under `VibrantLib/Classes/Weighment`; the
Windows Forms entry screens are under `CaneDevelopment/Weighments`.

### Masters and settings

The application includes screens for operational master data such as centres,
growers, villages, modes, transporters, trucks, officers, and weighing
parameters. Printing settings, counter/yard validation, and other application
settings are also represented.

### Reports and enquiries

The `CaneDevelopment/Report` folder contains operational, purchase, hourly,
pending, transport, payment, and exceptional-report screens. Supporting
report/query logic also resides under `VibrantLib/Classes/Report` and
`VibrantLib/Classes/Weighment`.

### Cane-development and business activities

`VibrantLib/Classes/Activity` contains activity logic such as calendar/
purchy operations, grower and area operations, transfers, loans, payments,
seed, items, and transport-related processes. These are shared business
classes; their exact deployment and menu availability should be checked in
the target environment.

### User management

The source includes user and role forms, action/menu rights, password
management, abnormal-operation permissions, and user release controls.
Access should be tested using the intended production roles rather than an
administrator account alone.

## 6. Database and configuration

### Database

- The application uses SQL Server via `System.Data.SqlClient`.
- `CaneDevelopment/App.Config` defines connection/configuration settings.
- Startup constructs the effective main connection string from a template
  and locally decrypted server settings.
- The legacy Entity Framework model is `VibrantLib/Model/canedb.edmx`.
- The source does not provide a complete, authoritative production schema or
  migration sequence. Use the database release owner for schema provisioning
  and changes.

### Application settings

The checked-in configuration includes settings controlling manual
weighment, print counters, company modes, print-service endpoints, background
appearance, and camera stream templates. These are deployment-specific;
verify them against the active site configuration before release. Do not copy
production addresses or credentials into documentation, issue reports, or
source-control examples.

### Logs and local files

Startup code creates local folders such as `log`, `ImgFileBackup`, and `FTP`
and may create or clear runtime log files. Confirm disk permissions, retention,
and backup requirements on the target workstation.

## 7. Printing and peripherals

The application includes configurable print layouts, for example
`CaneDevelopment/bin/x86/Debug/VIEW_GROSS_PRINT.purformat` and
`VIEW_MILLPUR_PRINT.purformat`. These XML layouts store display coordinates
(`PointX`/`PointY`) separately from print-format coordinates (`Row`/`Column`).
Other print files and printer-related forms/scripts are also present.

The repository includes references and code for peripheral integration,
including card readers, serial/port configuration, cameras/video, and
printing. Such features may require vendor drivers, native libraries,
supported hardware, and correct bitness. Test each required device and printer
on the actual target setup.

## 8. Build and run

1. Install Visual Studio with the .NET Framework 4.0 and 4.5 targeting packs.
2. Restore the solution's NuGet packages using the repository's existing
   package configuration.
3. Configure the site's database and local `server.txt` using the approved
   deployment process. Do not use production credentials in a development
   copy.
4. Check the `Weight` project references. Some references point to
   machine-specific or external vendor paths, and Crystal Reports and device
   runtimes may need separate installation.
5. Build `YaduGate.sln` using the platform/configuration required by the
   deployed peripherals. x86 is commonly important for legacy device/native
   dependencies, but verify the required bitness for the actual site.
6. Launch the `Weight` application from the configured build output and test
   login, database connectivity, weighment workflows, printing, and attached
   devices in a non-production environment.

The repository is a legacy .NET Framework solution, not an SDK-style
`dotnet` application. A successful build alone does not verify connectivity
to the production database or hardware.

## 9. Source map

| Path | Contents |
|---|---|
| `CaneDevelopment/Program.cs` | Application entry point and single-instance guard. |
| `CaneDevelopment/frmMain.cs` and `.Designer.cs` | Main shell, menu, startup wiring, and navigation. |
| `CaneDevelopment/frmLogin.cs` | Login form and session initialization. |
| `CaneDevelopment/Weighments/` | Weighment forms, masters, enquiries, printing, and operations. |
| `CaneDevelopment/Report/` | Report UI and report-specific implementations. |
| `CaneDevelopment/UserManagement/` | User, role, and action-management forms. |
| `VibrantLib/Classes/Weighment/` | Shared weighment and weighment-report logic. |
| `VibrantLib/Classes/Activity/` | Shared cane-development and business activity logic. |
| `VibrantLib/Classes/oracle/OracleDb.cs` | SQL Server query helper. |
| `VibrantLib/Classes/Constr.cs` | Shared configuration and active-session state. |
| `VibrantLib/Model/canedb.edmx` | Legacy Entity Framework database model. |
| `CaneDevelopment/App.Config` | Main application configuration; contains environment-specific settings. |
| `YaduGate.sln` | Visual Studio solution definition. |

## 10. Maintenance notes and limitations

- The project is large and contains legacy forms, generated designer files,
  copied binaries, and machine-specific references. Prefer small changes in
  the owning form/business class and preserve generated files with the Visual
  Studio designer where appropriate.
- The menu is not a complete feature specification: runtime rights and
  configuration can hide or alter options.
- Do not infer database column meanings or business rules solely from a form
  label. Confirm them against the schema and with the process owner.
- No complete automated test suite or authoritative environment setup guide
  was identified during this documentation pass. Validate critical
  weighment, cancellation, correction, and print flows manually against a
  test database and representative peripherals.
- Treat direct SQL, database updates performed during startup, and
  deployment-specific settings as high-impact changes requiring review and
  controlled testing.
