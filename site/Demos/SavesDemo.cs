using System.Runtime.InteropServices.JavaScript;
using Groundwork.Saves;

namespace Groundwork.Site;

/// <summary>A garden whose plants know their neighbours, which is the kind of tangle that is hard to save by hand.</summary>
public static partial class SavesDemo
{
    private sealed class Garden
    {
        public readonly List<Plant> Plants = new();
    }

    private sealed class Plant
    {
        public double X, Y;
        public int Kind;
        /// <summary>The plant next to it, which may well point back.</summary>
        public Plant? Friend;
    }

    private const string Slot = "garden";
    private static readonly GraphSettings Settings = new(typeof(Garden).Assembly);
    private static readonly SaveStore Store = new("/saves", "Garden");
    private static Garden _garden = new();

    /// <summary>Three numbers for each plant: x, y and kind. A fourth is the number of its friend, or -1.</summary>
    [JSExport]
    internal static double[] Plants() => _garden.Plants
        .SelectMany(p => new[] { p.X, p.Y, p.Kind, p.Friend == null ? -1 : _garden.Plants.IndexOf(p.Friend) }).ToArray();

    [JSExport]
    internal static void Add(double x, double y, int kind)
    {
        var plant = new Plant { X = x, Y = y, Kind = kind };
        plant.Friend = _garden.Plants.OrderBy(p => (p.X - x) * (p.X - x) + (p.Y - y) * (p.Y - y)).FirstOrDefault();
        if (plant.Friend != null) plant.Friend.Friend ??= plant;
        _garden.Plants.Add(plant);
    }

    [JSExport]
    internal static void Wreck() => _garden = new Garden();

    [JSExport]
    internal static string Save()
    {
        var slot = Store.Save(Slot, new SaveInfo { Title = $"{_garden.Plants.Count} plants" }, s => GraphWriter.Write(s, _garden, Settings));
        return $"Saved {_garden.Plants.Count} plants in {slot.Bytes} bytes.";
    }

    [JSExport]
    internal static string Load()
    {
        if (!Store.Exists(Slot)) return "There is no save yet.";
        try
        {
            Store.Load(Slot, (_, s) => _garden = GraphReader.Read<Garden>(s, Settings), out bool fromBackup);
            return fromBackup
                ? $"The save was damaged, so it used the backup: {_garden.Plants.Count} plants."
                : $"Loaded {_garden.Plants.Count} plants, friendships and all.";
        }
        catch (SaveException e) { return e.Message; }
    }

    /// <summary>Overwrites a few bytes in the middle of the newest save, as a failing disk might.</summary>
    [JSExport]
    internal static string Damage()
    {
        var path = Store.List().FirstOrDefault()?.Path;
        if (path == null || !File.Exists(path)) return "There is no save to damage yet.";
        var bytes = File.ReadAllBytes(path);
        for (int i = bytes.Length / 2; i < bytes.Length / 2 + 8 && i < bytes.Length; i++) bytes[i] ^= 0xFF;
        File.WriteAllBytes(path, bytes);
        return "The newest save is damaged. Now load it.";
    }
}
