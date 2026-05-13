using Newtonsoft.Json;

namespace RestaurantSystemMvc.Services;

public static class JsonService
{
    private static readonly string DataDirectory = Path.Combine(AppContext.BaseDirectory, "Data");

    public static List<T> Load<T>(string fileName)
    {
        try
        {
            Directory.CreateDirectory(DataDirectory);
            string path = Path.Combine(DataDirectory, fileName);
            if (!File.Exists(path)) return [];

            string json = File.ReadAllText(path, System.Text.Encoding.UTF8);
            return JsonConvert.DeserializeObject<List<T>>(json) ?? [];
        }
        catch
        {
            return [];
        }
    }

    public static void Save<T>(string fileName, IEnumerable<T> data)
    {
        try
        {
            Directory.CreateDirectory(DataDirectory);
            string path = Path.Combine(DataDirectory, fileName);
            string json = JsonConvert.SerializeObject(data, Formatting.Indented);
            File.WriteAllText(path, json, System.Text.Encoding.UTF8);
        }
        catch (Exception ex)
        {
            DevExpress.XtraEditors.XtraMessageBox.Show($"Veri kaydedilemedi: {ex.Message}", "Kayıt Hatası");
        }
    }
}
