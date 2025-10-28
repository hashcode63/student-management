namespace StudentManagementSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            string folderPath = Path.Combine(Environment.CurrentDirectory, "studentmanager");
            string filePath = Path.Combine(folderPath, "students.json");

            SaveToFile saveToFile = new SaveToFile(filePath);
            ReadFromFile readFromFile = new ReadFromFile(filePath);

            StudentManager manager = new StudentManager();
            manager.Students = readFromFile.LoadStudents() ?? new List<Student>();

            while (true)
            {
                Console.WriteLine("\n--- Student Management System ---");
                Console.WriteLine("1. Add Undergraduate Student");
                Console.WriteLine("2. Add Graduate Student");
                Console.WriteLine("3. View Students");
                Console.WriteLine("4. Search Student");
                Console.WriteLine("5. Remove Student");
                Console.WriteLine("6. Exit");
                Console.Write("Enter choice: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddUndergraduate(manager, saveToFile);
                        break;
                    case "2":
                        AddGraduate(manager, saveToFile);
                        break;
                    case "3":
                        manager.ViewStudents();
                        break;
                    case "4":
                        Console.Write("Enter ID to search: ");
                        if (int.TryParse(Console.ReadLine(), out int searchId))
                        {
                            var student = manager.SearchStudent(searchId);
                            if (student != null) student.DisplayDetails();
                            else Console.WriteLine("Student not found.");
                        }
                        else
                        {
                            Console.WriteLine("Invalid input. Please enter a valid number.");
                        }
                        break;
                    case "5":
                        Console.Write("Enter ID to remove: ");
                        if (int.TryParse(Console.ReadLine(), out int removeId))
                        {
                            if (manager.RemoveStudent(removeId))
                                Console.WriteLine("Student removed successfully.");
                            else
                                Console.WriteLine("Student not found.");
                        }
                        else
                        {
                            Console.WriteLine("Invalid input. Please enter a valid number.");
                        }
                        break;
                    case "6":
                        return;
                    default:
                        Console.WriteLine("Invalid choice, try again.");
                        break;
                }
            }
        }

        static void AddUndergraduate(StudentManager manager, SaveToFile saveToFile)
        {
            Console.Write("Enter ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id)) { Console.WriteLine("Invalid ID."); return; }
            Console.Write("Enter Name: ");
            string name = Console.ReadLine();
            Console.Write("Enter Age: ");
            if (!int.TryParse(Console.ReadLine(), out int age)) { Console.WriteLine("Invalid Age."); return; }
            Console.Write("Enter Course: ");
            string course = Console.ReadLine();
            Console.Write("Enter Year of Study: ");
            if (!int.TryParse(Console.ReadLine(), out int year)) { Console.WriteLine("Invalid Year."); return; }

            var student = new UndergraduateStudent
            {
                Id = id,
                Name = name,
                Age = age,
                Course = course,
                YearOfStudy = year
            };

            manager.AddStudent(student);
            Console.WriteLine("Undergraduate student added.");
            saveToFile.SaveStudents(manager.Students);
        }

        static void AddGraduate(StudentManager manager, SaveToFile saveToFile)
        {
            Console.Write("Enter ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id)) { Console.WriteLine("Invalid ID."); return; }
            Console.Write("Enter Name: ");
            string name = Console.ReadLine();
            Console.Write("Enter Age: ");
            if (!int.TryParse(Console.ReadLine(), out int age)) { Console.WriteLine("Invalid Age."); return; }
            Console.Write("Enter Course: ");
            string course = Console.ReadLine();
            Console.Write("Enter Thesis Title: ");
            string thesis = Console.ReadLine();

            var student = new GraduateStudent
            {
                Id = id,
                Name = name,
                Age = age,
                Course = course,
                ThesisTitle = thesis
            };

            manager.AddStudent(student);
            Console.WriteLine("Graduate student added.");
            saveToFile.SaveStudents(manager.Students);
        }
    }
}
    public class StudentManager
    {
        public List<Student> Students { get; set; } = new List<Student>();

        public void AddStudent(Student student)
        {
            Students.Add(student);
        }

        public void ViewStudents()
        {
            foreach (var student in Students)
            {
                student.DisplayDetails();
                Console.WriteLine();
            }
        }

        public Student SearchStudent(int id)
        {
            return Students.Find(s => s.Id == id);
        }

        public bool RemoveStudent(int id)
        {
            var student = SearchStudent(id);
            if (student != null)
            {
                Students.Remove(student);
                return true;
            }
            return false;
        }
    }

    public abstract class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Course { get; set; }

        public abstract void DisplayDetails();
    }

    public class UndergraduateStudent : Student
    {
        public int YearOfStudy { get; set; }

        public override void DisplayDetails()
        {
            Console.WriteLine($"ID: {Id}, Name: {Name}, Age: {Age}, Course: {Course}, Year: {YearOfStudy}");
        }
    }

    public class GraduateStudent : Student
    {
        public string ThesisTitle { get; set; } = null!;

        public override void DisplayDetails()
        {
            Console.WriteLine($"ID: {Id}, Name: {Name}, Age: {Age}, Course: {Course}, Thesis: {ThesisTitle}");
        }
    }

    public class SaveToFile
    {
        private string filePath;

        public SaveToFile(string filePath)
        {
            this.filePath = filePath;
        }

        public void SaveStudents(List<Student> students)
        {
            var json = System.Text.Json.JsonSerializer.Serialize(students, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }
    }

    public class ReadFromFile
    {
        private string filePath;

        public ReadFromFile(string filePath)
        {
            this.filePath = filePath;
        }

        public List<Student> LoadStudents()
        {
            if (!File.Exists(filePath)) return new List<Student>();

            var json = File.ReadAllText(filePath);
            return System.Text.Json.JsonSerializer.Deserialize<List<Student>>(json) ?? new List<Student>();
        }
    } 
