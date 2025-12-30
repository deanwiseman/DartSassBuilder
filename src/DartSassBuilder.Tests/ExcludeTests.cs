// ReSharper disable InconsistentNaming

namespace DartSassBuilder.Tests;

/// <summary>
/// Tests behavior when specific directories are excluded from generation ("foo" and "bar").
/// </summary>
public class ExcludeTests
{
    private static string workingDir;

    [Before(Class)]
    public static async Task GenerateFiles()
    {
        workingDir = Helper.GetTestDir<ExcludeTests>();
        await Helper.GenerateFiles(workingDir, ["-e", "foo", "bar"]);
    }

    /// <summary>
    /// Confirms that files inside the excluded "foo" and "bar" directories are not produced while other files are.
    /// </summary>
    [Test]
    public async Task ExcludeFooFilesTest()
    {
        var barFile = Path.Join(workingDir, "bar/bar.css");
        var fooFile = Path.Join(workingDir, "foo/foo.css");
        var testFile = Path.Join(workingDir, "test.css");

        await Assert.That(File.Exists(barFile)).IsFalse(); // excluded bar
        await Assert.That(File.Exists(fooFile)).IsFalse(); // excluded foo
        await Assert.That(File.Exists(testFile)).IsTrue();

        File.Delete(testFile);
    }
}