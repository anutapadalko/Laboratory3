using System.Text.Json;
using System.Text.Json.Serialization;
using Lab3.Models;

namespace Lab3.Persistence;

public static class JsonStorage
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true,
        Converters = { new DateOnlyJsonConverter() }
    };

    public static async Task<ScientistsFile?> LoadAsync(string path)
    {
        using var fs = File.OpenRead(path);
        return await JsonSerializer.DeserializeAsync<ScientistsFile>(fs, Options);
    }

    public static async Task SaveAsync(string path, ScientistsFile data)
    {
        using var fs = File.Create(path);
        await JsonSerializer.SerializeAsync(fs, data, Options);
    }
}
public sealed class DateOnlyJsonConverter : JsonConverter<DateOnly>
{
    private const string Format = "yyyy-MM-dd";
    public override DateOnly Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        => DateOnly.ParseExact(reader.GetString()!, Format);
    public override void Write(Utf8JsonWriter writer, DateOnly value, JsonSerializerOptions options)
        => writer.WriteStringValue(value.ToString(Format));
}
