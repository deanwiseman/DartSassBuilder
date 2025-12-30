using System;
using CommandLine;
using DartSassHost;

namespace DartSassBuilder;

public abstract class GenericOptions
{
    [Option(shortName: 'l', longName: "level", Required = false,
        HelpText = "Specify the level of output (silent, default, verbose)")]
    public OutputLevel OutputLevel { get; set; } = OutputLevel.Default;

    [Option(shortName: 'p', longName: "parallelism", Required = false, Default = 4,
        HelpText = "Max degree of parallelism (number of concurrent V8 engines).")]
    public int Parallelism { get; set; }

    public CompilationOptions SassCompilationOptions { get; } = new()
    {
        OutputStyle = OutputStyle.Compressed
    };

    [Option(longName: "outputstyle", Required = false,
        HelpText = "Specify the style of output (compressed, compact, nested, expanded)")]
    public OutputStyle OutputStyle
    {
        get => SassCompilationOptions.OutputStyle;
        set => SassCompilationOptions.OutputStyle = value;
    }
}

public enum OutputLevel
{
    Silent,
    Default,
    Verbose
}