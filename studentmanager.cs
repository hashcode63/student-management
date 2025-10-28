namespace StudentManagementSystem
{
    public class StudentManager
    {
        public List<Student> Students { get; set; } = new List<Student>();

        public void AddStudent(Student student) => Students.Add(student);

        public void ViewStudents()
        {
            if (Students.Count == 0)
            {
                Console.WriteLine("No students found.");
                return;
            }

            foreach (var student in Students)
                student.DisplayDetails(); // Polymorphism
        }

        public Student? SearchStudent(int id)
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
}

