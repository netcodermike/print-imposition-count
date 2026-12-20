using System.Text.Json;

try
{
    if (args.Length != 1) throw new ArgumentException("Pass one JSON input file");
    using var data = JsonDocument.Parse(File.ReadAllText(args[0]));
    var keys = new HashSet<string>(StringComparer.Ordinal);
    foreach (var field in data.RootElement.EnumerateObject())
        if (!keys.Add(field.Name)) throw new ArgumentException($"Duplicate field: {field.Name}");
    Console.WriteLine(JsonSerializer.Serialize(Analyze(data.RootElement)));
    return 0;
}
catch (Exception error) when (error is IOException or JsonException or FormatException
                               or ArgumentException or InvalidOperationException
                               or KeyNotFoundException or OverflowException)
{
    Console.Error.WriteLine(error.Message);
    return 2;
}

static object Analyze(JsonElement input)
{
    int pages = input.GetProperty("pages").GetInt32();
    int copies = input.GetProperty("copies").GetInt32();
    int perSide = input.GetProperty("pages_per_side").GetInt32();
    int setup = input.GetProperty("setup_sheets").GetInt32();
    bool duplex = input.GetProperty("duplex").GetBoolean();
    if (pages < 1 || copies < 1 || perSide < 1 || setup < 0) throw new ArgumentException("Invalid print job dimensions");
    long slots = (duplex ? 2L : 1L) * perSide;
    long sheets = (pages + slots - 1) / slots;
    return new { run_blank_slots = (sheets * slots - pages) * copies, sheets_per_copy = sheets, run_sheets = sheets * copies + setup, blank_slots_per_copy = sheets * slots - pages };
}
