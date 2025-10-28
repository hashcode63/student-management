namespace StudentManagementSystem
{
    // Abstract base class
    public abstract class Student
    {
        int age; // Encapsulation (private field)

        public int Id { get; set; }
        public string? Name { get; set; }
        public int Age
        {
            get => age;
            set
            {
                if (value < 16)
                    throw new ArgumentException("Age must be 16 or older.");
                age = value;
            }
        }
        public string? Course { get; set; }

        // Abstract method (Abstraction)
        public abstract void DisplayDetails();
    }
}
