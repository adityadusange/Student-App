using StudentManegenent.Model;


namespace StudentManegenent.Controller
{
    class StudentManager
    {
        private List<Student> students = new List<Student>();


        public void AddStudent(Student obj)
        {
            students.Add(obj);
        }

        public void ViewAllStudents()
        {
            Console.WriteLine("\n--- Student List ---");
            foreach (var s in students)
                s.DisplayInfo();
        }

        public void SearchByRoll(int a)
        {
            var student = students.Find(s => s.RollNo == a);
            if (student != null)
            {
                student.DisplayInfo();
            }
            else
            {
                Console.WriteLine("Student does not exist in the current context");
            }

        }
        
        public void CalculateAverage()
        {

             if (students.Count == 0)
            {
                Console.WriteLine("⚠️ No students to calculate average.");
                return;
            }
            double avg = students.Average(s => s.Marks);
            Console.WriteLine($"📊 Average Marks: {avg}");

        }

        
    }
}