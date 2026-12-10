# Colony Management Toolkit

A RimWorld 1.6 mod designed to provide additional tools and statistics to help players manage their colonies.

## Features

### Colony Overview

- Display the number of colonists.
- Display the number of prisoners.

### Power Statistics

- Total power production.
- Total power consumption.
- Overall power balance.
- Total stored energy and battery capacity.
- Battery charge percentage.
- Estimated energy autonomy based on the current power balance.

## Requirements

- RimWorld 1.6
- .NET SDK
- Visual Studio Code 

## Installation

1. Download or clone this repository.
2. Configure the RimWorld managed assemblies path in `Directory.Build.props`.
3. Build the project.
4. Copy the generated `ColonyManagementToolkit.dll` into the mod's `Assemblies` folder.
5. Enable the mod in RimWorld.

## Building the project

Create a local `Directory.Build.props` file at the root of the repository, using `Directory.Build.props.example` as a template.

Set `RimWorldManagedPath` to your RimWorld `Managed` directory.

Then run:

```powershell
dotnet build .\Source\ColonyManagementToolkit.csproj
```

## Project Structure

```text
ColonyManagementToolkit/
├── About/
├── Assemblies/
├── Defs/
├── Source/
│   ├── Core/
│   ├── View/
│   ├── ColonyManagementToolkitMod.cs
│   └── ColonyManagementToolkit.csproj
├── Directory.Build.props.example
├── .gitignore
├── LICENSE
└── README.md
```

## License

This project is licensed under the MIT License. See the `LICENSE` file for details.

## Compatibility

Developed for RimWorld 1.6.

