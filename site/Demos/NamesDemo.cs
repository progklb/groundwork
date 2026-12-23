using System.Runtime.InteropServices.JavaScript;
using Groundwork.Foundation;
using Groundwork.Names;

namespace Groundwork.Site;

/// <summary>Names from rules, and names that sound like the ones you type in.</summary>
public static partial class NamesDemo
{
    private static readonly Grammar Grammar = new Grammar()
        .Add("elf", "{elfStart}{elfMiddle?0.6}{elfEnd} {elfA}{elfB}")
        .Add("elfStart", "Ae", "Cel", "Ela", "Gal", "Ith", "Lae", "Mir", "Nai", "Syl", "Tha")
        .Add("elfMiddle", "la", "ri", "lan", "ae", "va", "nor")
        .Add("elfEnd", "wen", "riel", "lith", "dor", "las", "rion", "ara")
        .Add("elfA", "Moon", "Star", "Silver", "Dawn", "Leaf", "Mist")
        .Add("elfB", "whisper", "song", "bough", "glade", "brook", "weaver")
        .Add("goblin", "{goblinStart}{goblinEnd} {goblinA}{goblinB}")
        .Add("goblinStart", "Snik", "Grib", "Zit", "Nob", "Skab", "Bog", "Gnar", "Mug")
        .Add("goblinEnd", "s", "ik", "ug", "nit", "a", "it")
        .Add("goblinA", "Mud", "Rat", "Snot", "Toad", "Grub", "Muck")
        .Add("goblinB", "nose", "ear", "tooth", "biter", "licker", "foot")
        .Add("tavern", "The {mood} {beast}", "The {beast} and {thing}", "{Goblin}'s Place")
        .Add("mood", "Sleepy", "Laughing", "Crooked", "Golden", "Damp", "Suspicious")
        .Add("beast", "Badger", "Dragon", "Goose", "Mole", "Unicorn", "Herring")
        .Add("thing", "Anvil", "Barrel", "Candle", "Pickaxe", "Trumpet", "Turnip")
        .Add("sword", "{Foe}{doom}", "The {doomed} of {foe}s")
        .Add("foe", "troll", "goblin", "dragon", "wolf", "ghost")
        .Add("doom", "bane", "bite", "render", "splitter")
        .Add("doomed", "Sorrow", "Reckoning", "Bane", "Last Laugh");

    private static readonly string[] Rules = { "elf", "goblin", "tavern", "sword" };
    private static readonly Rng Rng = new(Environment.TickCount);
    private static NameBook _book = new();

    [JSExport]
    internal static string[] Invent(int rule, int count)
    {
        _book = new NameBook();
        return Enumerable.Range(0, count).Select(_ => _book.Take(() => Grammar.Invent(Rng, Rules[rule]))).ToArray();
    }

    /// <summary>Invents names that sound like these, which are separated by commas or new lines.</summary>
    [JSExport]
    internal static string[] Imitate(string examples, int memory, int count)
    {
        var names = examples.Split(new[] { ',', '\n' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (names.Length == 0) return Array.Empty<string>();
        var model = new NameModel(names, memory);
        _book = new NameBook();
        return Enumerable.Range(0, count).Select(_ => _book.Take(() => model.Invent(Rng, 3, 14))).ToArray();
    }
}
