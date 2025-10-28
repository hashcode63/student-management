using System.Text.Json;

namespace StudentManagementSystem
{
    public class SaveToFile
    {
        private readonly string filePath;

        public SaveToFile(string filePath)
        {
            // Ensure the directory exists
            string? directory = Path.GetDirectoryName(filePath);
            if (directory != null && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            this.filePath = filePath;
        }

        public void SaveStudents(List<Student> students)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(students, options);
            File.WriteAllText(filePath, json);
            Console.WriteLine("Students saved to file successfully.");
        }
    }
}
