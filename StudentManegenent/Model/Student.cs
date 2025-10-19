namespace StudentManegenent.Model
{
    public class Student
    {
        public int RollNo { get; set; }
        public string Name { get; set; }
        public int Marks { get; set; }

        public void DisplayInfo()
        {
            Console.WriteLine($"{RollNo} - {Name} - {Marks}");
        }
    }
}





