using CommandLine;
using System.Collections.Generic;

namespace DartSassBuilder;

[Verb("directory", isDefault: true)]
public class DirectoryOptions : GenericOptions
{
    [Value(index: 0, Required = false, HelpText = "Directory in which to run. Defaults to current directory.")]
    public string Directory { get; set; } = System.IO.Directory.GetCurrentDirectory();

    [Option(
        shortName: 'e', longName: "exclude", Required = false,
        HelpText = "Specify explicit directories to exclude. Overrides the default.",
        Default = new[]
        {
            "bin",
            "obj",
            "logs",
            "node_modules",
            ".vs",
            ".git",
            ".github"
        })]
    public IEnumerable<string> ExcludedDirectories { get; set; }
}