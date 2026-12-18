using System.Text.Json;
using MasterHub.Core.Rendering.Icons;
using SkiaSharp;

if (args.Length != 2)
    throw new ArgumentException("Usage: ProfileIconRenderer <profiles-dir> <output-dir>");

string profilesDir = Path.GetFullPath(args[0]);
string outputDir = Path.GetFullPath(args[1]);
Directory.CreateDirectory(outputDir);

var names = new SortedSet<string>(StringComparer.Ordinal);
foreach (string file in Directory.EnumerateFiles(profilesDir, "*.json"))
{
    using JsonDocument document = JsonDocument.Parse(File.ReadAllText(file));
    if (!document.RootElement.TryGetProperty("Keys", out JsonElement keys) || keys.ValueKind != JsonValueKind.Array)
        throw new InvalidDataException($"Profile has no Keys array: {file}");
    foreach (JsonElement key in keys.EnumerateArray())
    {
        if (!key.TryGetProperty("ImagePath", out JsonElement pathElement)) continue;
        string? path = pathElement.GetString();
        if (path is not null && path.StartsWith("lucide:", StringComparison.OrdinalIgnoreCase))
            names.Add(path["lucide:".Length..].Trim());
    }
}

foreach (string name in names)
{
    using SKBitmap? bitmap = IconLibrary.Shared.Render(name, "#ffffff", 144, paddingPercent: 12);
    if (bitmap is null) throw new InvalidDataException($"Production icon library cannot render '{name}'.");
    using SKImage image = SKImage.FromBitmap(bitmap);
    using SKData data = image.Encode(SKEncodedImageFormat.Png, 100);
    File.WriteAllBytes(Path.Combine(outputDir, name + ".png"), data.ToArray());
}
Console.WriteLine($"Rendered {names.Count} Lucide icons with MasterHub.Core.IconLibrary.");
