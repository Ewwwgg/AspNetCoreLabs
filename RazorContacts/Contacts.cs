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

    private List<ContactRow> Load() => File.Exists(FilePath)
        ? JsonSerializer.Deserialize<List<ContactRow>>(File.ReadAllText(FilePath))
          ?? throw new InvalidDataException("Не вдалося прочитати дані контактів.")
        : [];

    private void Save(List<ContactRow> rows)
    {
        var file = FilePath;
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        var temporary = file + ".tmp";
        File.WriteAllText(temporary, JsonSerializer.Serialize(rows));
        File.Move(temporary, file, overwrite: true);
    }

    public IReadOnlyList<ContactRow> List()
    {
        lock (gate) return Load().OrderBy(x => x.Name, StringComparer.CurrentCultureIgnoreCase).ToList();
    }

    public void Add(ContactInput input)
    {
        lock (gate)
        {
            var rows = Load();
            rows.Add(new(rows.Count == 0 ? 1 : checked(rows.Max(x => x.Id) + 1),
                input.Name.Trim(), input.Email.Trim()));
            Save(rows);
        }
    }
    public ContactRow? Get(int id)
    {
        lock (gate) return Load().FirstOrDefault(x => x.Id == id);
    }

    public bool Update(int id, ContactInput input)
    {
        lock (gate)
        {
            var rows = Load();
            var index = rows.FindIndex(x => x.Id == id);
            if (index < 0) return false;
            rows[index] = new(id, input.Name.Trim(), input.Email.Trim());
            Save(rows);
            return true;
        }
    }

    public bool Delete(int id)
    {
        lock (gate)
        {
            var rows = Load();
            if (rows.RemoveAll(x => x.Id == id) == 0) return false;
            Save(rows);
            return true;
        }
    }
}
