using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace AOC
{
    public class SharedUtilities
    {
        // More robust path resolution - find the data directory by searching
        // upward from the assembly location, looking for a "data" folder.
        // This is more robust than a fixed-depth Parent chain.
        private static string FindDataDirectory()
        {
            var codeBase = typeof(SharedUtilities).Assembly.CodeBase;
            if (Uri.TryCreate(codeBase, UriKind.Absolute, out var uri) && uri != null)
            {
                var baseDir = Path.GetDirectoryName(uri.AbsolutePath);
                if (baseDir != null)
                {
                    // Search upward from the bin directory looking for "data"
                    var searchDir = baseDir;
                    for (int i = 0; i < 10; i++) // limit search depth
                    {
                        var dataDir = Path.Combine(searchDir, "data");
                        if (Directory.Exists(dataDir))
                        {
                            return dataDir;
                        }
                        // Go up one level
                        var parent = Path.GetDirectoryName(searchDir);
                        if (parent == null) break;
                        searchDir = parent;
                    }
                }
            }

            // Fallback: look for data folder relative to the application's current directory
            var fallback = Path.Combine(Directory.GetCurrentDirectory(), "data");
            if (Directory.Exists(fallback))
            {
                return fallback;
            }

            // Last resort: return AppContext.BaseDirectory
            return Path.GetDirectoryName(System.AppContext.BaseDirectory);
        }

        private static string projectDir = Path.GetDirectoryName(FindDataDirectory());

        public static string[] LoadData(string dayPath)
        {
            // Build path: projectRoot/data/dayPath
            string inputFile = Path.Combine(projectDir, "data", dayPath);

            if (!File.Exists(inputFile))
            {
                // Try alternative: data folder two levels up from project root
                var altPath = Path.Combine(projectDir, "..", "data", dayPath);
                if (File.Exists(altPath))
                    inputFile = altPath;
            }

            if (!File.Exists(inputFile))
            {
                // Try: data folder relative to the executing assembly's directory
                var assemblyDir = Path.GetDirectoryName(typeof(SharedUtilities).Assembly.Location);
                if (assemblyDir != null)
                {
                    var alt2 = Path.Combine(assemblyDir, "data", dayPath);
                    if (File.Exists(alt2))
                        inputFile = alt2;
                }
            }

            if (!File.Exists(inputFile))
            {
                // Try: data folder in the current directory
                var alt3 = Path.Combine(Directory.GetCurrentDirectory(), "data", dayPath);
                if (File.Exists(alt3))
                    inputFile = alt3;
            }

            if (!File.Exists(inputFile))
            {
                throw new FileNotFoundException(
                    $"Could not find data file. Searched: " +
                    $"{Path.Combine(projectDir, "data", dayPath)}, " +
                    $"{Path.Combine(projectDir, "..", "data", dayPath)}, " +
                    $"{Path.Combine(Path.GetDirectoryName(typeof(SharedUtilities).Assembly.Location), "data", dayPath)}, " +
                    $"{Path.Combine(Directory.GetCurrentDirectory(), "data", dayPath)}");
            }

            string[] lines = File.ReadAllLines(inputFile);

            return lines;
        }
    }
}