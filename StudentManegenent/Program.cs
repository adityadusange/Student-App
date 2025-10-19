using StudentManegenent.Model;
using StudentManegenent.Controller;

class Program
{
    static void Main()
    {
        StudentManager manager = new StudentManager();
        while (true)
        {
            Console.WriteLine("\n===== Student Management =====");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. View All Students");
            Console.WriteLine("3. Search by Roll No");
            Console.WriteLine("4. Calculate Average Marks");
            Console.WriteLine("5. Exit");
            Console.Write("Choose an option: ");

            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.Write("Enter Roll No: ");
                    int roll = int.Parse(Console.ReadLine());
                    Console.Write("Enter Name: ");
                    string name = Console.ReadLine();
                    Console.Write("Enter Marks: ");
                    int marks = int.Parse(Console.ReadLine());
                    manager.AddStudent(new Student { RollNo = roll, Name = name, Marks = marks });
                    break;

                case 2:
                    manager.ViewAllStudents();
                    break;

                case 3:
                    Console.Write("Enter Roll No: ");
                    int searchRoll = int.Parse(Console.ReadLine());
                    manager.SearchByRoll(searchRoll);
                    break;

                case 4:
                    manager.CalculateAverage();
                    break;

                case 5:
                    Console.WriteLine("👋 Exiting...");
                    return;

                default:
                    Console.WriteLine("⚠️ Invalid choice!");
                    break;
            }
        }
    }
}
