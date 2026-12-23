using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Xunit;

namespace Groundwork.Tests;

/// <summary>Keeps the layers apart, and keeps the .NET and Unity descriptions of each package saying the same thing.</summary>
public class ArchitectureTests
{
    private static readonly string Root = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(Here())!, "..", ".."));
    private static string Here([CallerFilePath] string path = "") => path;

    private static IEnumerable<string> Files(string folder, string pattern) =>
        Directory.Exists(Path.Combine(Root, folder)) ? Directory.GetFiles(Path.Combine(Root, folder), pattern, SearchOption.AllDirectories) : Array.Empty<string>();

    public static IEnumerable<object[]> Packages => Files("src", "*.csproj").Select(p => new object[] { Path.GetRelativePath(Root, p).Replace('\\', '/') });

    private static string Layer(string project) => project.Split('/')[1];

    private static string[] References(string project) =>
        XDocument.Load(Path.Combine(Root, project)).Descendants("ProjectReference")
            .Select(r => Path.GetFullPath(Path.Combine(Root, Path.GetDirectoryName(project)!, r.Attribute("Include")!.Value.Replace('\\', '/'))))
            .Select(p => Path.GetRelativePath(Root, p).Replace('\\', '/')).ToArray();

    private static JsonElement Json(string path) => JsonDocument.Parse(File.ReadAllText(path)).RootElement;

    [Theory, MemberData(nameof(Packages))]
    public void APackage_OnlyUsesTheLayersBelowIt(string project)
    {
        var allowed = Layer(project) switch
        {
            "Foundation" => Array.Empty<string>(),
            "Core" => new[] { "Foundation" },
            "Systems" => new[] { "Foundation", "Core" },
            var other => throw new Xunit.Sdk.XunitException($"There is no layer called {other}."),
        };
        Assert.All(References(project), r => Assert.Contains(Layer(r), allowed));
        Assert.Empty(XDocument.Load(Path.Combine(Root, project)).Descendants("PackageReference"));
    }

    [Theory, MemberData(nameof(Packages))]
    public void APackage_KnowsNoEngine(string project)
    {
        var folder = Path.GetDirectoryName(project)!;
        foreach (var file in Files(folder, "*.cs"))
            Assert.DoesNotContain(File.ReadLines(file), l => l.Contains("UnityEngine") || l.Contains("UnityEditor") || l.Contains("using Godot"));
        Assert.True(Json(Path.Combine(Root, Path.ChangeExtension(project, ".asmdef"))).GetProperty("noEngineReferences").GetBoolean());
    }

    [Theory, MemberData(nameof(Packages))]
    public void APackage_HasTheSameReferencesInUnity(string project)
    {
        var asmdef = Json(Path.Combine(Root, Path.ChangeExtension(project, ".asmdef")));
        Assert.Equal(Path.GetFileNameWithoutExtension(project), asmdef.GetProperty("name").GetString());
        Assert.Equal(References(project).Select(Path.GetFileNameWithoutExtension).OrderBy(x => x),
            asmdef.GetProperty("references").EnumerateArray().Select(r => r.GetString()).OrderBy(x => x));
        Assert.True(File.Exists(Path.Combine(Root, Path.GetDirectoryName(project)!, "README.md")), "It needs a README.");
        Assert.True(Directory.Exists(Path.Combine(Root, "tests", Path.GetFileName(Path.GetDirectoryName(project)!) + ".Tests")), "It needs tests.");
    }

    [Fact]
    public void EveryPackage_HasTheVersionOfTheRepo()
    {
        var version = XDocument.Load(Path.Combine(Root, "Directory.Build.props")).Descendants("Version").Single().Value;
        foreach (var file in Files("src", "package.json").Concat(Files("adapters", "package.json")))
        {
            var package = Json(file);
            Assert.True(version == package.GetProperty("version").GetString(), $"{file} should say {version}.");
            if (package.TryGetProperty("dependencies", out var needs))
                Assert.All(needs.EnumerateObject().Where(d => d.Name.Contains("groundwork")), d => Assert.Equal(version, d.Value.GetString()));
        }
        Assert.Contains($"## {version}", File.ReadAllText(Path.Combine(Root, "CHANGELOG.md")));
    }

    /// <summary>
    /// Unity's templates leave some modules out, and then an adapter that uses one without saying so doesn't compile. Nothing here
    /// compiles the adapters, so this looks for the names that have come up. Add to it when an adapter uses another module.
    /// </summary>
    [Fact]
    public void AnAdapterForUnity_NamesTheModulesItUses()
    {
        var modules = new (string Module, string Uses)[]
        {
            ("animation", @"\b(Animator|AnimationClip|AnimationEvent)\b"),
            ("audio", @"\bAudio(Clip|Source|Listener)\b"),
            ("imgui", @"\b(GUI|GUILayout|GUIContent|GUIStyle|EditorGUI|EditorGUILayout)\b"),
            ("particlesystem", @"\bParticleSystem\b"),
            ("physics", @"\b(Physics|Collider|Collision|Rigidbody|RaycastHit)\b"),
            ("physics2d", @"\b(Physics|Collider|Collision|Rigidbody|RaycastHit)2D\b"),
        };
        foreach (var file in Files("adapters/Unity", "package.json"))
        {
            var folder = Path.GetRelativePath(Root, Path.GetDirectoryName(file)!);
            var code = string.Join("\n", Files(folder, "*.cs").SelectMany(File.ReadLines).Where(l => !l.TrimStart().StartsWith("//")));
            var used = modules.Where(m => Regex.IsMatch(code, m.Uses)).Select(m => "com.unity.modules." + m.Module);
            var named = Json(file).GetProperty("dependencies").EnumerateObject().Select(d => d.Name).Where(d => d.StartsWith("com.unity.modules."));
            Assert.Equal(used, named.OrderBy(d => d, StringComparer.Ordinal));
        }
    }

    /// <summary>Unity identifies files by the ids in their .meta files, so those have to be committed and never repeat.</summary>
    [Fact]
    public void EveryFileUnitySees_HasAMetaFile()
    {
        var ids = new HashSet<string>();
        foreach (var package in Files("src", "package.json").Concat(Files("adapters", "package.json")))
            foreach (var path in Directory.GetFileSystemEntries(Path.GetDirectoryName(package)!, "*", SearchOption.AllDirectories))
            {
                if (path.EndsWith(".meta")) { Assert.True(Path.Exists(path[..^5]), $"{path} is left over."); continue; }
                Assert.True(File.Exists(path + ".meta"), $"{path} has no .meta file. Run tools/make-metas.sh.");
                Assert.True(ids.Add(File.ReadLines(path + ".meta").First(l => l.StartsWith("guid: "))), $"{path}.meta repeats an id.");
            }
    }

    [Theory, MemberData(nameof(Packages))]
    public void APackage_IsOnTheWebsite(string project)
    {
        var folder = Path.GetDirectoryName(project)!.Replace('\\', '/');
        var name = Path.GetFileName(folder);
        var find = Json(Path.Combine(Root, "site", "wwwroot", "finds.json")).EnumerateArray().Single(f => f.GetProperty("path").GetString() == folder);
        Assert.Equal(name, find.GetProperty("key").GetString());
        Assert.Equal(Layer(project).ToLowerInvariant(), find.GetProperty("layer").GetString());
        Assert.Equal(References(project).Select(r => Path.GetFileName(Path.GetDirectoryName(r))).OrderBy(x => x),
            find.GetProperty("needs").EnumerateArray().Select(n => n.GetString()).OrderBy(x => x));
        Assert.True(File.Exists(Path.Combine(Root, "site", "Demos", name + "Demo.cs")), "It needs a demo in C#.");
        Assert.True(File.Exists(Path.Combine(Root, "site", "wwwroot", "demos", name + ".js")), "It needs a page for the demo.");
    }

    /// <summary>One convention, so that people find everything in the same three places.</summary>
    [Fact]
    public void UnityMenus_AreAllUnderGroundwork()
    {
        foreach (var file in Files("adapters/Unity", "*.cs"))
        {
            var code = File.ReadAllText(file);
            var group = Path.GetFileName(Path.GetDirectoryName(file));
            foreach (Match menu in Regex.Matches(code, @"(MenuItem\(|string Menu = |AddComponentMenu\(|menuName = )""([^""]*)"""))
            {
                string path = menu.Groups[2].Value;
                string start = menu.Groups[1].Value switch
                {
                    "AddComponentMenu(" => $"Groundwork/{group}/",
                    "menuName = " => "Groundwork/",
                    _ => "Tools/Groundwork/",
                };
                Assert.True(path == "" || path.StartsWith(start), $"{file} has the menu '{path}', which should start with '{start}'.");
            }
        }
    }
}
