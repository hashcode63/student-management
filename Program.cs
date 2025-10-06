namespace StudentManagementSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            StudentManager manager = new StudentManager();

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
                        AddUndergraduate(manager);
                        break;
                    case "2":
                        AddGraduate(manager);
                        break;
                    case "3":
                        manager.ViewStudents();
                        break;
                    case "4":
                        Console.Write("Enter ID to search: ");
                        int searchId = int.Parse(Console.ReadLine());
                        var student = manager.SearchStudent(searchId);
                        if (student != null) student.DisplayDetails();
                        else Console.WriteLine("Student not found.");
                        break;
                    case "5":
                        Console.Write("Enter ID to remove: ");
                        int removeId = int.Parse(Console.ReadLine());
                        if (manager.RemoveStudent(removeId))
                            Console.WriteLine("Student removed successfully.");
                        else
                            Console.WriteLine("Student not found.");
                        break;
                    case "6":
                        return;
                    default:
                        Console.WriteLine("Invalid choice, try again.");
                        break;
                }
            }
        }

        static void AddUndergraduate(StudentManager manager)
        {
            Console.Write("Enter ID: ");
            int id = int.Parse(Console.ReadLine());
            Console.Write("Enter Name: ");
            string name = Console.ReadLine();
            Console.Write("Enter Age: ");
            int age = int.Parse(Console.ReadLine());
            Console.Write("Enter Course: ");
            string course = Console.ReadLine();
            Console.Write("Enter Year of Study: ");
            int year = int.Parse(Console.ReadLine());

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
        }

        static void AddGraduate(StudentManager manager)
        {
            Console.Write("Enter ID: ");
            int id = int.Parse(Console.ReadLine());
            Console.Write("Enter Name: ");
            string name = Console.ReadLine();
            Console.Write("Enter Age: ");
            int age = int.Parse(Console.ReadLine());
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
        }
    }
}
