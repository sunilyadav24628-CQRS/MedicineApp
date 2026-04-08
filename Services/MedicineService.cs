using System.Text.Json;
using MedicineApp.Models;

namespace MedicineApp.Services
{
    public class MedicineService
    {
        private readonly string filePath = "Data/medicines.json";

        public List<Medicine> GetAll()
        {
            if (!File.Exists(filePath))
                return new List<Medicine>();

            var json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<Medicine>>(json) ?? new List<Medicine>();
        }

        public void Add(Medicine medicine)
        {
            var medicines = GetAll();
            medicines.Add(medicine);

            var json = JsonSerializer.Serialize(medicines, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(filePath, json);
        }
        public void Update(int index, Medicine medicine)
        {
            var medicines = GetAll();

            if (index >= 0 && index < medicines.Count)
            {
                medicines[index] = medicine;

                var json = JsonSerializer.Serialize(medicines, new JsonSerializerOptions
                {
                    WriteIndented = true
                });

                File.WriteAllText(filePath, json);
            }
        }

        public void Delete(int index)
        {
            var medicines = GetAll();

            if (index >= 0 && index < medicines.Count)
            {
                medicines.RemoveAt(index);

                var json = JsonSerializer.Serialize(medicines, new JsonSerializerOptions
                {
                    WriteIndented = true
                });

                File.WriteAllText(filePath, json);
            }
        }
    }
}