# ShapeLibrary

ShapeLibrary is a .NET MAUI Blazor Hybrid app for designing glass shapes, editing their dimensions, and calculating their surface area. It provides an interactive SVG preview that updates as you change the measurements.

## Features

- **Rectangle:** Enter a width and height in millimetres.
- **Rectangle with cut corners:** Enter the width and height, then set the top-left, top-right, bottom-left, and bottom-right corner cuts in millimetres.
- **Regular hexagon:** Enter the side length in millimetres.
- **Live preview and area:** See the selected shape and its dimensions update as you edit valid inputs. The app displays the area in square metres and shows the formula used.
- **Input validation:** Dimensions must be positive. Cut sizes must be non-negative and fit within the rectangle's edges.

## Area calculations

All input lengths are in millimetres. The app converts the calculated area from square millimetres to square metres by dividing by 1,000,000.

- Rectangle: `width * height`
- Rectangle with cut corners: `width * height - 0.5 * (topLeft^2 + topRight^2 + bottomLeft^2 + bottomRight^2)`
- Regular hexagon: `(3 * sqrt(3) / 2) * sideLength^2`

## Requirements

- .NET 10 SDK
- .NET MAUI workload for the platforms you want to build
- Visual Studio 2026 with the **.NET MAUI** workload is the recommended setup on Windows

The project targets Android (`net10.0-android`) and, depending on the host operating system, iOS (`net10.0-ios`), Mac Catalyst (`net10.0-maccatalyst`), and Windows (`net10.0-windows10.0.19041.0`). Building for iOS or Mac Catalyst requires macOS and the corresponding Apple development tools.

## Build and run

Clone the repository and open `ShapeLibrary.slnx` in Visual Studio. Restore the required MAUI workloads if prompted, choose an installed platform target and device or emulator, and run the `ShapeLibrary` project.

On Windows, you can build the Windows target from the repository root with:

```powershell
dotnet build .\ShapeLibrary\ShapeLibrary.csproj -f net10.0-windows10.0.19041.0
```

To build the Android target (with the Android MAUI workload installed):

```powershell
dotnet build .\ShapeLibrary\ShapeLibrary.csproj -f net10.0-android
```

## Project layout

- `ShapeLibrary/Components/Pages/Welcome.razor` — welcome screen and app entry point
- `ShapeLibrary/Components/Pages/Home.razor` — shape selection, input, preview, validation, and area display
- `ShapeLibrary/Models/` — shape models and area calculations
- `ShapeLibrary/Platforms/` — platform-specific MAUI startup and configuration
- `ShapeLibrary/Resources/` — icons, fonts, images, and splash screen assets

## License

No license has been specified yet. Ask the repository owner before reusing or redistributing this project.
