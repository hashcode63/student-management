namespace StudentManagementSystem
{
    public class GraduateStudent : Student
    {
        public string? ThesisTitle { get; set; }

        public override void DisplayDetails()
        {
            Console.WriteLine($"[Graduate] ID: {Id}, Name: {Name}, Age: {Age}, Course: {Course}, Thesis: {ThesisTitle}");
        }
    }
}
