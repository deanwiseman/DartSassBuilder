using CommandLine;
using DartSassHost;
using DartSassHost.Helpers;
using JavaScriptEngineSwitcher.V8;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace DartSassBuilder;

/// <summary>
/// Represents the main program responsible for compiling Sass files to CSS.
/// </summary>
/// <param name="options">Generic options used to configure compilation and logging.</param>
public class Program(GenericOptions options)
{
    /// <summary>
    /// Gets the generic options supplied to the program.
    /// </summary>
    public GenericOptions Options { get; } = options;

    /// <summary>
    /// Program entry point. Parses command-line arguments and executes compilation tasks.
    /// </summary>
    /// <param name="args">Command-line arguments passed to the application.</param>
    public static async Task Main(string[] args)
    {
        var parser = new Parser(configuration: parserSettings =>
        {
            parserSettings.CaseInsensitiveEnumValues = true;
            parserSettings.AutoHelp = true;
            parserSettings.HelpWriter = Console.Out;
        });

        await parser.ParseArguments<DirectoryOptions, FilesOptions>(args)
            .WithNotParsed(_ => Environment.Exit(1))
            .WithParsedAsync(async obj =>
            {
                var program = new Program(obj as GenericOptions);

                switch (obj)
                {
                    case DirectoryOptions directory:
                    {
                        program.WriteLine($"Sass compile directory: {directory.Directory}");

                        var files = GetAllSassFiles(directory.Directory, directory.ExcludedDirectories);
                        await program.CompileFilesParallelAsync(files);

                        break;
                    }
                    case FilesOptions file:
                    {
                        program.WriteLine($"Sass compile files");

                        await program.CompileFilesParallelAsync(file.Files);

                        break;
                    }
                    default:
                        throw new ArgumentException("Invalid commandline option parsing");
                }

                program.WriteLine("Sass files compiled");
            });
    }

    /// <summary>
    /// Recursively enumerates all Sass files (.scss and .sass) under the given root directory.
    /// Excludes files whose file name starts with '_' (partials) and directories present in <paramref name="excludedDirectories"/>
    /// </summary>
    /// <param name="rootDirectory">The root directory to search.</param>
    /// <param name="excludedDirectories">Directory names to exclude from the search (case-insensitive).</param>
    /// <returns>Enumerable of full file paths to Sass files to compile.</returns>
    private static IEnumerable<string> GetAllSassFiles(string rootDirectory, IEnumerable<string> excludedDirectories)
    {
        var excludedSet =
            new HashSet<string>(excludedDirectories ?? [], StringComparer.OrdinalIgnoreCase);
        var stack = new Stack<string>();
        stack.Push(rootDirectory);

        while (stack.Count > 0)
        {
            var current = stack.Pop();

            foreach (var file in Directory.EnumerateFiles(current)
                         .Where(f => (f.EndsWith(".scss", StringComparison.OrdinalIgnoreCase) ||
                                      f.EndsWith(".sass", StringComparison.OrdinalIgnoreCase))
                                     && !Path.GetFileName(f).StartsWith('_')))
            {
                yield return file;
            }

            foreach (var dir in Directory.EnumerateDirectories(current))
            {
                if (!excludedSet.Contains(new DirectoryInfo(dir).Name))
                {
                    stack.Push(dir);
                }
            }
        }
    }

    /// <summary>
    /// Compiles the provided Sass files in parallel, writing resulting CSS files only when content changed.
    /// Uses a pool of <see cref="SassCompiler"/> instances to reduce engine creation overhead.
    /// </summary>
    /// <param name="sassFiles">A collection of Sass file paths to compile.</param>
    /// <returns>A task representing the asynchronous compilation operation.</returns>
    private async Task CompileFilesParallelAsync(IEnumerable<string> sassFiles)
    {
        var filesToCompile = sassFiles.ToArray();
        if (filesToCompile.Length == 0)
        {
            return;
        }

        var compilerPool = new ConcurrentBag<SassCompiler>();
        var hasErrors = false;

        try
        {
            await Parallel.ForEachAsync(filesToCompile, new ParallelOptions
            {
                MaxDegreeOfParallelism = Math.Max(1, Options.Parallelism)
            }, async (file, ct) =>
            {
                if (!compilerPool.TryTake(out var sassCompiler))
                {
                    sassCompiler = new SassCompiler(() => new V8JsEngineFactory().CreateEngine());
                }

                try
                {
                    WriteVerbose($"Processing: {file}");

                    var result = sassCompiler.CompileFile(file, options: Options.SassCompilationOptions);

                    var cssFile = Path.ChangeExtension(file, ".css");
                    var newHash = ComputeHash(result.CompiledContent);
                    string oldHash = null;

                    if (File.Exists(cssFile))
                    {
                        var oldContent = await File.ReadAllTextAsync(cssFile, ct);
                        oldHash = ComputeHash(oldContent);
                    }

                    if (oldHash != newHash)
                    {
                        await File.WriteAllTextAsync(cssFile, result.CompiledContent, ct);
                    }
                }
                catch (SassException e)
                {
                    hasErrors = true;
                    Console.WriteLine($"Error in {file}:");
                    Console.WriteLine(SassErrorHelpers.GenerateErrorDetails(e));
                }
                finally
                {
                    compilerPool.Add(sassCompiler);
                }
            });
        }
        catch (Exception e) when (e is not SassException)
        {
            Console.WriteLine($"A critical error occurred: {e.Message}");
            hasErrors = true;
        }
        finally
        {
            foreach (var compiler in compilerPool)
            {
                compiler.Dispose();
            }
        }

        if (hasErrors)
        {
            Environment.Exit(1);
        }
    }

    /// <summary>
    /// Computes an SHA-256 hash of the given text (UTF-8) and returns the result as a Base64 string.
    /// </summary>
    /// <param name="text">The input text to hash.</param>
    /// <returns>Base64-encoded SHA-256 hash of the input text.</returns>
    private static string ComputeHash(string text)
    {
        var bytes = Encoding.UTF8.GetBytes(text);
        var hash = SHA256.HashData(bytes);
        return Convert.ToBase64String(hash);
    }

    /// <summary>
    /// Writes a line to the console when the configured output level is at least <see cref="OutputLevel.Default"/>.
    /// </summary>
    /// <param name="line">The line to write.</param>
    private void WriteLine(string line)
    {
        if (Options.OutputLevel >= OutputLevel.Default)
        {
            Console.WriteLine(line);
        }
    }

    private void WriteVerbose(string line)
    {
        if (Options.OutputLevel >= OutputLevel.Verbose)
        {
            Console.WriteLine(line);
        }
    }
}