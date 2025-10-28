using System.Text.Json;

namespace StudentManagementSystem
{
    public class ReadFromFile
    {
        readonly string filePath;

        public ReadFromFile(string filePath)
        {
            // Ensure the directory exists
            string? directory = Path.GetDirectoryName(filePath);
            if (directory != null && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            this.filePath = filePath;
        }

        public List<Student> LoadStudents()
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine("File not found. Returning an empty list.");
                return new List<Student>();
            }

            string json = File.ReadAllText(filePath);
            var students = JsonSerializer.Deserialize<List<Student>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            Console.WriteLine("Students loaded from file successfully.");
            return students ?? new List<Student>();
        }
    }
}
