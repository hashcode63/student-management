namespace StudentManagementSystem
{
    public class UndergraduateStudent : Student
    {
        public int YearOfStudy { get; set; }

        public override void DisplayDetails()
        {
            Console.WriteLine($"[Undergraduate] ID: {Id}, Name: {Name}, Age: {Age}, Course: {Course}, Year: {YearOfStudy}");
        }
    }
}
