# SysInfo CLI

SysInfo CLI is a small C# command-line application that displays a snapshot of the current system. It initially targets Windows and uses native .NET APIs.

## Features

- Hostname
- Operating system description
- Operating system architecture
- Logical processor count available to the process
- .NET runtime version
- System uptime, including days when applicable

## Technology and prerequisites

- C# and .NET 10; no external dependencies
- .NET 10 SDK to build and run the project
- Git to clone the repository

## Project structure

```text
SysInfo/
├── AGENTS.md
├── README.md
├── SysInfo.slnx
└── SysInfo.CLi/
    ├── SysInfo.CLi.csproj
    ├── Program.cs
    ├── Output/
    │   └── ConsoleOutput.cs
    └── SystemInfo/
        ├── SystemInfoProvider.cs
        └── SystemInfoSnapshot.cs
```

`Program` is the entry point and coordinates the components. `SystemInfoProvider` collects system data, `SystemInfoSnapshot` holds the results, and `ConsoleOutput` formats and displays them. The project file defines the application configuration; the solution file groups the project.

## Getting started

```sh
git clone https://github.com/kevstack22/sysinfo-cli.git
cd sysinfo-cli
dotnet build SysInfo.slnx
dotnet run --project SysInfo.CLi
```

## Example output

The values below are fictional:

```text
Hostname:                DEV-WORKSTATION
Operating system:        Microsoft Windows 11.0.26100
System architecture:     X64
Logical processor count: 8
.NET runtime version:    10.0.0
System uptime:           2 days, 03:15:42
```

## Roadmap

Potential future improvements include automated tests, additional system information, and support for alternative output formats.
