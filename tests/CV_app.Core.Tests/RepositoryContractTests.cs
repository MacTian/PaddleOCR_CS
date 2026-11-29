using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Xunit;

namespace CV_app.Core.Tests
{
    public class RepositoryContractTests
    {
        [Fact]
        public void EveryRuntimeParameterHasADefault()
        {
            string root = FindRepositoryRoot();
            var runtimeKeys = new HashSet<string>();

            foreach (string file in Directory.EnumerateFiles(root, "*.cs"))
            {
                string text = File.ReadAllText(file);
                foreach (Match match in Regex.Matches(
                    text,
                    "getValue\\(\"([^\"]+)\"\\)"))
                {
                    runtimeKeys.Add(match.Groups[1].Value);
                }
            }

            string defaultsFile = Path.Combine(
                root,
                "Core",
                "AppParameterDefaults.cs");
            string defaultsText = File.ReadAllText(defaultsFile);
            var defaultKeys = new HashSet<string>(
                Regex.Matches(defaultsText, "\\{ \"([^\"]+)\",")
                    .Cast<Match>()
                    .Select(match => match.Groups[1].Value));

            string[] missing = runtimeKeys
                .Where(key => !defaultKeys.Contains(key))
                .OrderBy(key => key)
                .ToArray();
            Assert.Empty(missing);
        }

        [Fact]
        public void SourceAndProjectFilesDoNotContainDeveloperAbsolutePaths()
        {
            string root = FindRepositoryRoot();
            string[] files = Directory
                .EnumerateFiles(root, "*.cs", SearchOption.AllDirectories)
                .Concat(Directory.EnumerateFiles(
                    root,
                    "*.csproj",
                    SearchOption.AllDirectories))
                .Where(file => !file.Contains(
                    Path.DirectorySeparatorChar + "obj" + Path.DirectorySeparatorChar))
                .Where(file => !file.Contains(
                    Path.DirectorySeparatorChar + "bin" + Path.DirectorySeparatorChar))
                .Where(file => !file.Contains(
                    Path.DirectorySeparatorChar + "tests" + Path.DirectorySeparatorChar))
                .ToArray();

            string[] forbidden =
            {
                @"D:\",
                @"D:/",
                @"..\ccdl",
                "MyReleaseProjects",
                "PC2_D",
                @"repos\SQ"
            };

            foreach (string file in files)
            {
                string text = File.ReadAllText(file);
                foreach (string value in forbidden)
                    Assert.DoesNotContain(value, text);
            }
        }

        [Fact]
        public void RuntimeDatabaseIsNotCommitted()
        {
            string root = FindRepositoryRoot();
            Assert.False(File.Exists(Path.Combine(root, "app.cfg")));
        }

        private static string FindRepositoryRoot()
        {
            DirectoryInfo current = new DirectoryInfo(AppContext.BaseDirectory);
            while (current != null)
            {
                if (File.Exists(Path.Combine(current.FullName, "CV_app.csproj")))
                    return current.FullName;
                current = current.Parent;
            }

            throw new InvalidOperationException("Could not locate repository root.");
        }
    }
}
