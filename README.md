<div align="center">

# DartSassBuilder

A high-performance, dart-compiled version of [LibSassBuilder](https://github.com/johan-v-r/LibSassBuilder), using [DartSassHost](https://github.com/Taritsyn/DartSassHost)

[![GitHub Release](https://img.shields.io/github/v/release/deanwiseman/DartSassBuilder?style=for-the-badge)](https://github.com/deanwiseman/DartSassBuilder/releases)
[![GitHub License](https://img.shields.io/github/license/deanwiseman/DartSassBuilder?style=for-the-badge)](blob/main/LICENSE)
[![GitHub Actions Workflow Status](https://img.shields.io/github/actions/workflow/status/deanwiseman/DartSassBuilder/dotnet-core.yml?style=for-the-badge)](https://github.com/deanwiseman/DartSassBuilder/releases)
[![NuGet Downloads](https://img.shields.io/nuget/dt/DartSassBuilder?style=for-the-badge)](https://www.nuget.org/packages/DartSassBuilder)
</div>

---

## 🚀 Key Features

- **Blazing Fast:** Supports **Parallel Processing** with an optimized **V8 Object Pool** to minimize initialization overhead.
- **Smart Rebuilds:** Built-in **SHA256 Hashing** ensures files are only overwritten if the compiled content actually changed.
- **Fault Tolerant:** Processes all files even if some contain errors, providing a complete report at the end.
- **Modern .NET:** Fully supports **.NET 8, 9, and 10**.
- **Incremental MSBuild:** Advanced change detection in `.targets` for faster development cycles.

---

## :package: [NuGet Package](https://www.nuget.org/packages/DartSassBuilder)

The `DartSassBuilder` package integrates directly into your build pipeline. It works out-of-the-box with MSBuild and `dotnet build`.

### Customizing the Build
Fine-tune the behavior in your `.csproj`:

```xml
<PropertyGroup>
  <DartSassParallelism>4</DartSassParallelism>

  <DartSassOutputStyle Condition="'$(Configuration)' == 'Release'">compressed</DartSassOutputStyle>
  <DartSassOutputStyle Condition="'$(Configuration)' == 'Debug'">expanded</DartSassOutputStyle>
  
  <DartSassOutputLevel>default</DartSassOutputLevel>
  
  <DartSassMessageLevel>High</DartSassMessageLevel>
</PropertyGroup>
```

### Manual File Selection
```xml
<PropertyGroup>
  <EnableDefaultSassItems>false</EnableDefaultSassItems>
</PropertyGroup>

<ItemGroup>
  <SassFile Include="Styles/main.scss" />
  <SassFile Include="Vendor/**/*.scss" Exclude="Vendor/legacy/**" />
</ItemGroup>
```

---

## :desktop: [.NET Global Tool](https://www.nuget.org/packages/DartSassBuilder-Tool)

Install the CLI tool globally:

```bash
dotnet tool install --global DartSassBuilder-Tool
```

### Usage
The tool uses a verb-based CLI for directory or file-based processing:

```bash
dsb directory [path] [options]
dsb files [file1] [file2] [options]
```

### Options
| Option | Description |
| :--- | :--- |
| `-p, --parallelism` | Max number of concurrent V8 engine instances (Default: 4). |
| `--outputstyle` | Style: `compressed`, `compact`, `nested`, `expanded`. |
| `-l, --level` | Output level: `silent`, `default`, `verbose`. |
| `-e, --exclude` | (Directory only) Explicit directories to exclude. |

### Examples
```bash
# Compile current directory with default 4 threads
dsb directory .

# Compile with 8 threads for larger projects
dsb directory . -p 8

# Exclude specific folders
dsb directory . -e node_modules .git .vs
```

---

## Requirements

**Runtime:** Requires [.NET 8](https://dotnet.microsoft.com/download/dotnet/8.0) or newer installed on the machine.\
**Project:** Supports projects targeting [.NET 8](https://dotnet.microsoft.com/download/dotnet/8.0), [NET 9](https://dotnet.microsoft.com/download/dotnet/9.0), or [NET 10](https://dotnet.microsoft.com/download/dotnet/10.0).

## Support
Powered by [DartSassHost](https://github.com/Taritsyn/DartSassHost), including native V8 support for Windows, Linux, and macOS (x64 & arm64).

---

### Development & Contribution
To package the tool locally:
```powershell
./package.ps1 -PackageDir 'C:/LocalPackages' -Version '1.2.0'
```