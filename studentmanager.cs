
namespace StudentManagementSystem
{
    public class StudentManager
    {
         List<Student> students = new List<Student>();

        public void AddStudent(Student student) => students.Add(student);

        public void ViewStudents()
        {
            if (students.Count == 0)
            {
                Console.WriteLine("No students found.");
                return;
            }

            foreach (var student in students)
                student.DisplayDetails(); // Polymorphism
        }

        public Student SearchStudent(int id)
        {
            return students.Find(s => s.Id == id);
        }

        public bool RemoveStudent(int id)
        {
            var student = SearchStudent(id);
            if (student != null)
            {
                students.Remove(student);
                return true;
            }
            return false;
        }
    }
}
