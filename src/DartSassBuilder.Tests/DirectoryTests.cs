// ReSharper disable InconsistentNaming

namespace DartSassBuilder.Tests;

/// <summary>
/// Tests file generation behavior when the builder is configured to include the "logs" directory.
/// </summary>
public class DirectoryTests
{
    private static string workingDir;

    [Before(Class)]
    public static async Task GenerateFiles()
    {
        workingDir = Helper.GetTestDir<DirectoryTests>();
        await Helper.GenerateFiles(workingDir, ["./logs"]);
    }

    /// <summary>
    /// Checks that files outside the "logs" directory are not produced, that files inside a nested
    /// excluded "bin" folder are not produced, and that files directly in the "logs" directory are produced.
    /// </summary>
    [Test]
    public async Task ExplicitDirectoryTest()
    {
        var barFile = Path.Join(workingDir, "foo/bar.css");
        var binFile = Path.Join(workingDir, "logs/bin/bin-file.css");
        var logsFile = Path.Join(workingDir, "logs/logs-file.css");

        await Assert.That(File.Exists(barFile)).IsFalse(); // not in ./logs directory
        await Assert.That(File.Exists(binFile)).IsFalse(); // inside ./logs, but excluded by default nested bin folder
        await Assert.That(File.Exists(logsFile)).IsTrue(); // inside ./logs

        File.Delete(logsFile);
    }

    /// <summary>
    /// Verifies that a file in a subdirectory of "logs" (e.g. "logs/dialogs") is included and produced
    /// because it does not exactly match the excluded "logs" pattern.
    /// </summary>
    [Test]
    public async Task IncludedDirectoryTest()
    {
        var dialogsFile = Path.Join(workingDir, "logs/dialogs/dialog-file.css");

        await Assert.That(
                File.Exists(
                    dialogsFile))
            .IsTrue(); // inside ./logs/dialogs directory, but included as it doesn't explicitly match "logs"

        File.Delete(dialogsFile);
    }
}