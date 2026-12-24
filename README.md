# Network Monitoring System

A multi-user desktop application for managing and analyzing computer activity in a corporate network. The system is built with C#, Windows Forms, Microsoft SQL Server and TCP sockets.

The project was developed as Laboratory Work No. 3 for the **Network Technologies** university course.

## Features

- Manage computers, users and computer activity metrics.
- Perform CRUD operations on database records.
- Search, filter and sort data.
- Generate statistics for individual computers and the network as a whole.
- Calculate average, minimum and maximum metric values.
- Generate reports for a day, week or month.
- Export data to CSV and TXT files.
- Record database operations and incoming network commands in an event log.
- Restrict administrative operations according to user roles.
- Support multiple client connections through a multithreaded TCP server.
- Demonstrate exclusive table locking in SQL Server.

## Technology Stack

| Technology | Purpose |
|---|---|
| C# | Application logic |
| Windows Forms | Desktop user interface |
| Microsoft SQL Server | Relational database |
| ADO.NET | Database access |
| TCP sockets | Client-server communication |
| System.Threading | Background processing and concurrent connections |

## System Architecture

The application follows a client-server architecture with a dedicated database server.

```text
Client 1 ──┐
           ├── TCP ── SERVER application ── SQL Server
Client 2 ──┘              │
                      EventsLog
```

The same Windows Forms application supports two operating modes:

### SERVER

- Connects to the SQL Server database.
- Provides access to database management and reporting features.
- Starts a TCP listener on port `9000`.
- Handles incoming client connections in separate threads.
- Processes commands and records events.

### CLIENT

- Connects to the server using its IP address and TCP port.
- Sends text commands and displays server responses.
- Does not require a direct connection to SQL Server.

## Database Structure

The database contains four main tables:

| Table | Purpose |
|---|---|
| `Users` | User information and access roles |
| `Computers` | Computer information, including hostname and IP address |
| `Metrics` | Recorded computer activity metrics |
| `EventsLog` | Database operations and network command history |

## Supported Network Commands

| Command | Description |
|---|---|
| `PING` | Check server availability |
| `ECHO <text>` | Return the supplied text |
| `GET_PC_LIST` | Retrieve the list of computers |
| `GET_USERS` | Retrieve users and their roles |
| `GET_METRICS <id>` | Retrieve metrics for a computer by ID |

Example:

```text
GET_METRICS 3
```

The server retrieves the metrics associated with computer ID 3 and returns the result as text.

## User Roles

### Administrator

- View and manage database records.
- Add, edit and delete users, computers and metrics.
- Start the server.
- Review event logs.
- Generate and export reports.

### User

- Send supported read-only network commands.
- View server responses.
- Cannot perform administrative database operations or start the server.

## Concurrency and Event Logging

The application demonstrates concurrent client handling using separate threads and exclusive table locks using the SQL Server `TABLOCKX` hint.

The event log records operations such as:

- Data retrieval and modification.
- Filtering and report generation.
- Incoming network commands.
- Client IP addresses and event timestamps.

## Getting Started

### Requirements

- Windows
- Visual Studio with .NET desktop development support
- Microsoft SQL Server
- SQL Server Management Studio (optional)

### Run the Application

1. Clone the repository.
2. Open the solution in Visual Studio.
3. Create and configure the database in SQL Server.
4. Update the database connection string for the server application.
5. Build and run the application.
6. Select `SERVER` mode to start the TCP server.
7. Launch another instance in `CLIENT` mode and enter the server IP address.

For local testing, use `127.0.0.1`. For testing across multiple computers, use the server's reachable IP address and ensure TCP port `9000` is available.

## Testing

The following scenarios were covered during laboratory testing:

- Server startup and database connectivity.
- Client-server communication over TCP.
- Adding, editing and deleting database records.
- Concurrent access and table locking.
- User role restrictions.
- Event logging.
- Filtering, sorting and statistical report generation.
- Communication between two computers over a network.

## Screenshots

The application interface, server and client modes, event log and statistical reports are demonstrated in the laboratory report.

## Academic Context

- **Course:** Network Technologies
- **Laboratory:** No. 3
- **Individual assignment:** No. 11 — Collection, Accounting and Analysis of Computer Network Activity
- **University:** Oles Honchar Dnipro National University

## Author

Tetiana Matviichuk
