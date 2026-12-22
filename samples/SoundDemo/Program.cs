using Groundwork.Sound;

// Renders a few sounds to .wav files, without a game engine: dotnet run --project samples/SoundDemo [folder]
var folder = args.Length > 0 ? args[0] : "sounds";
Directory.CreateDirectory(folder);

var recipes = new Dictionary<string, SynthRecipe>
{
    ["pop"] = new() { Seconds = 0.12f, Layers = { [0] = new() { Level = 0.6f, StartHz = 420f, EndHz = 980f, Attack = 0.05f } } },
    ["fanfare"] = new() { Seconds = 0.6f, Layers = { [0] = new() { Wave = SynthWave.Triangle, Steps = new[] { 392f, 523f, 659f, 784f }, Power = 1f } } },
    ["bell"] = new() { Seconds = 1.6f, Layers = { [0] = new() { Wave = SynthWave.Mallet, StartHz = 523f, EndHz = 523f, Envelope = SynthEnvelope.Hold } } },
    ["wind"] = new()
    {
        Seconds = 2f,
        Layers = { [0] = new() { Wave = SynthWave.Noise, Level = 0.25f, Envelope = SynthEnvelope.Swell, Power = 1f, FlutterDepth = 0.3f, FlutterRate = 2f } },
    },
};

foreach (var (name, recipe) in recipes)
{
    var path = Path.Combine(folder, name + ".wav");
    using var file = File.Create(path);
    WavFile.Write(file, recipe.Render());
    Console.WriteLine(path);
}
