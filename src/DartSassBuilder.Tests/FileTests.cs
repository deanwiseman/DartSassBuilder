// ReSharper disable InconsistentNaming

namespace DartSassBuilder.Tests;

/// <summary>
/// Tests that generated CSS files are created in the expected locations and that excluded files are not produced.
/// </summary>
public class FileTests
{
    private static string workingDir;

    [Before(Class)]
    public static async Task GenerateFiles()
    {
        workingDir = Helper.GetTestDir<FileTests>();
        await Helper.GenerateFiles(workingDir, ["./"]);
    }

    /// <summary>
    /// Ensures that the builder produces CSS files for both the new and indented Sass formats.
    /// </summary>
    [Test]
    [Arguments("test-new-format.css")]
    [Arguments("test-indented-format.css")]
    public async Task FileExistsTest(string cssFileName)
    {
        var cssFilePath = Path.Join(workingDir, cssFileName);

        await Assert.That(File.Exists(Path.Join(workingDir, cssFileName))).IsTrue();

        File.Delete(cssFilePath);
    }

    /// <summary>
    /// Validates that files placed in common excluded locations (root, "bin", "logs", "node_modules", "obj") are not produced.
    /// </summary>
    [Test]
    [Arguments("", "_ignored.css")]
    [Arguments("bin", "bin-file.css")]
    [Arguments("logs", "logs-file.css")]
    [Arguments("node_modules", "app.css")]
    [Arguments("obj", "obj-file.css")]
    public async Task ExcludedFilesTest(string subFolder, string cssFileName)
    {
        var cssFilePath = Path.Join(workingDir, subFolder, cssFileName);

        await Assert.That(File.Exists(cssFilePath)).IsFalse();
    }
}