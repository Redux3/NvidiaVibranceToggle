# NvidiaVibranceToggle
> this tool has been tested on an rtx 3070

A lightweight tool for switching between two NVIDIA Digital Vibrance values with one click.

## Usage
1. Download and extract the .zip from the releases tab

2. Set your preferred default Digital Vibrance value in NVIDIA Control Panel.
3. Run the application with the `-v` argument to configure the second value:

   ```powershell
   .\NvidiaVibranceToggle.exe -v
   ```

4. Select your display and enter the second vibrance value.
5. Launch the application without arguments to switch between the two configured values:

   ```powershell
   .\NvidiaVibranceToggle.exe
   ```

You can also create a Windows shortcut and assign a keyboard shortcut to it.

The application does not require a background process.
## Configuration

Settings are stored at:

```text
%LocalAppData%\VibranceToggle\config.json
```
## Prerequisites

- Windows 10 or Windows 11 (64-bit).
- NVIDIA graphics card with Digital Vibrance support.
- NVIDIA graphics drivers installed.

## Building from source

### Requirements

- .NET SDK (matching the project's target framework).
- Visual Studio or another compatible C# development environment.
- Git (optional, for cloning the repository).

### Instructions

1. Clone the repository:

   ```bash
   git clone https://github.com/Redux3/NvidiaVibranceToggle.git
   ```

2. Navigate to the repository directory:

   ```bash
   cd NvidiaVibranceToggle
   ```

3. Restore the NuGet dependencies:

   ```bash
   dotnet restore
   ```

4. Build the application:

   ```bash
   dotnet build -c Release
   ```

Alternatively, open the `.slnx` solution file in Visual Studio,
select the Release configuration and build the solution.

## Dependencies

- [NvAPIWrapper.Net](https://github.com/falahati/NvAPIWrapper) — LGPL-3.0.

Dependencies are automatically restored through NuGet when
building the project.

## License

MIT License
