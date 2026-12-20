using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace RazorContacts;

public sealed record ContactRow(int Id, string Name, string Email);

public sealed class ContactInput
{
    [Display(Name = "Ім’я")]
    [Required(ErrorMessage = "Вкажіть ім’я.")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "Введіть від 2 до 80 символів.")]
    public string Name { get; set; } = "";

    [Display(Name = "Електронна пошта")]
    [Required(ErrorMessage = "Вкажіть електронну пошту.")]
    [StringLength(254, ErrorMessage = "Адреса не може перевищувати 254 символи.")]
    [EmailAddress(ErrorMessage = "Введіть коректну адресу електронної пошти.")]
    public string Email { get; set; } = "";
}

public sealed class ContactStore(IHostEnvironment host, IConfiguration config)
{
    private readonly object gate = new();
    private string FilePath => Path.GetFullPath(
        config["Contacts:DataFile"] ?? "App_Data/contacts.json", host.ContentRootPath);

    private sealed record Snapshot(int NextId, List<ContactRow> Rows);

    private Snapshot Load()
    {
        if (!File.Exists(FilePath)) return new(1, []);
        using var contents = JsonDocument.Parse(File.ReadAllText(FilePath));
        if (contents.RootElement.ValueKind != JsonValueKind.Array)
            return contents.RootElement.Deserialize<Snapshot>()
                ?? throw new InvalidDataException("Не вдалося прочитати дані контактів.");

        // Early tags stored an array. Preserve their records on upgrade.
        var rows = contents.RootElement.Deserialize<List<ContactRow>>()!;
        return new(rows.Count == 0 ? 1 : checked(rows.Max(x => x.Id) + 1), rows);
    }

    private void Save(Snapshot data)
    {
        var file = FilePath;
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        var temporary = file + ".tmp";
        File.WriteAllText(temporary, JsonSerializer.Serialize(data));
        File.Move(temporary, file, overwrite: true);
    }

    public IReadOnlyList<ContactRow> List()
    {
        lock (gate) return Load().Rows.OrderBy(x => x.Name, StringComparer.CurrentCultureIgnoreCase).ToList();
    }

    public void Add(ContactInput input)
    {
        lock (gate)
        {
            var data = Load();
            data.Rows.Add(new(data.NextId, input.Name.Trim(), input.Email.Trim()));
            Save(data with { NextId = checked(data.NextId + 1) });
        }
    }
    public ContactRow? Get(int id)
    {
        lock (gate) return Load().Rows.FirstOrDefault(x => x.Id == id);
    }

    public bool Update(int id, ContactInput input)
    {
        lock (gate)
        {
            var data = Load();
            var rows = data.Rows;
            var index = rows.FindIndex(x => x.Id == id);
            if (index < 0) return false;
            rows[index] = new(id, input.Name.Trim(), input.Email.Trim());
            Save(data);
            return true;
        }
    }

    public bool Delete(int id)
    {
        lock (gate)
        {
            var data = Load();
            var rows = data.Rows;
            if (rows.RemoveAll(x => x.Id == id) == 0) return false;
            Save(data);
            return true;
        }
    }
}
