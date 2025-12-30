using System.Diagnostics;
using System.Xml.Linq;

// ReSharper disable InconsistentNaming
namespace DartSassBuilder.Tests;

/// <summary>
/// Helper utilities used by the test project to locate the DartSassBuilder project,
/// produce test working directories and run the builder to generate files.
/// </summary>
public static class Helper
{
    /// <summary>
    /// The target framework moniker (TFM) detected for the local environment/project.
    /// </summary>
    private static readonly string TFM = GetCurrentTFM();

    /// <summary>
    /// Path to the `DartSassBuilder` project directory relative to the test assembly base directory.
    /// </summary>
    private static string DartSassBuilderPath =>
        Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "DartSassBuilder");

    /// <summary>
    /// Returns a test directory path for the given test type `T` under the test assembly base directory.
    /// </summary>
    /// <typeparam name="T">The test class type used to name the directory.</typeparam>
    /// <returns>Full path to the test directory for the provided type.</returns>
    public static string GetTestDir<T>() =>
        Path.Combine(AppContext.BaseDirectory, typeof(T).Name);

    /// <summary>
    /// Runs the `dotnet run` command for the `DartSassBuilder` project with the provided arguments
    /// and ensures it exits successfully. Reads standard output and error streams and throws an
    /// exception if the process exits with a non-zero code.
    /// </summary>
    /// <param name="workingDir">The working directory to run the process in.</param>
    /// <param name="args">Arguments to forward to the builder.</param>
    /// <returns>A task that completes when the process has exited and verification is done.</returns>
    /// <exception cref="Exception">Thrown when the `dotnet` process cannot be started or exits with a non-zero code.</exception>
    public static async Task GenerateFiles(string workingDir, string[] args)
    {
        var processInfo = new ProcessStartInfo
        {
            FileName = "dotnet",
            ArgumentList = { "run", "--project", DartSassBuilderPath, "--framework", TFM, "--" },
            WorkingDirectory = workingDir,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false
        };

        foreach (var arg in args)
        {
            processInfo.ArgumentList.Add(arg);
        }

        Debug.WriteLine($"Starting process with arguments: {processInfo.Arguments}");

        using var process = Process.Start(processInfo) ?? throw new Exception("Could not start dotnet process.");
        var stdErrTask = process.StandardError.ReadToEndAsync();
        var stdOutTask = process.StandardOutput.ReadToEndAsync();

        await process.WaitForExitAsync();

        var stdOut = await stdOutTask;
        var stdErr = await stdErrTask;

        if (process.ExitCode != 0)
        {
            var fullError = string.IsNullOrWhiteSpace(stdErr) ? stdOut : stdErr;
            throw new Exception(
                $"DartSassBuilder failed with ExitCode {process.ExitCode}.\n" +
                $"TFM: {TFM}\n" +
                $"Dir: {workingDir}\n" +
                $"Error: {fullError}");
        }
    }

    /// <summary>
    /// Attempts to determine the current target framework moniker (TFM) by comparing
    /// available TFMs in the `DartSassBuilder` project file with the runtime's target framework.
    /// </summary>
    /// <returns>The matched TFM string.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the current test runtime framework does not match any of the 
    /// target frameworks defined in the <c>DartSassBuilder.csproj</c> file.
    /// </exception>
    public static string GetCurrentTFM()
    {
        var projectTFMs = GetTFMs().ToList();
        var runtimeTFM = AppContext.TargetFrameworkName?.Replace(".NETCoreApp,Version=v", "net");

        return projectTFMs.FirstOrDefault(tfm => tfm.Equals(runtimeTFM, StringComparison.OrdinalIgnoreCase))
               ?? throw new InvalidOperationException(
                   $"The current test runtime framework '{runtimeTFM}' is not supported by the DartSassBuilder project. " +
                   $"Supported frameworks are: {string.Join(", ", projectTFMs)}");
    }

    /// <summary>
    /// Reads the `DartSassBuilder` project file to extract declared target frameworks.
    /// </summary>
    /// <returns>Enumerable of TFM strings declared in the project file, or an empty enumerable on error.</returns>
    private static IEnumerable<string> GetTFMs()
    {
        try
        {
            var csproj = Directory.GetFiles(DartSassBuilderPath,
                "*.csproj").Single();
            var doc = XDocument.Load(csproj);
            var tfmElement = doc.Descendants().Single(e => e.Name.LocalName == "TargetFrameworks");

            return tfmElement.Value.Split([';'], StringSplitOptions.RemoveEmptyEntries)
                .Select(t => t.Trim());
        }
        catch
        {
            return [];
        }
    }
}