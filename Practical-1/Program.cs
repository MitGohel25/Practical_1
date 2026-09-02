using System;

namespace Practical_1
{
    public class Student
    {
        public int AdmissionId;
        public string Name;
        public string Course;
        public int Sem;

        private int fees;
        private const double ScholarshipRate = 0.10;
        private bool isEligible;

        public Student()
        {
            Console.WriteLine("============================");
            Console.WriteLine("  Student Admission System  ");
            Console.WriteLine("============================");

            Course = "Computer Engineering";
            Sem = 5;
        }

        public void ReadStudentDetails()
        {
            Console.Write("Enter Admission Id: ");
            AdmissionId = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Name: ");
            Name = Console.ReadLine();

            Console.Write("Enter Course: ");
            Course = Console.ReadLine();

            Console.Write("Enter Semester: ");
            Sem = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Fees: ");
            fees = Convert.ToInt32(Console.ReadLine());
        }

        public void CheckScholarshipEligibility()
        {
            isEligible = fees <= 50000;
        }

        public void DisplayStudentDetails()
        {
            double finalFees = fees;

            if (isEligible)
            {
                finalFees -= fees * ScholarshipRate;
            }

            Console.WriteLine("\n============================");
            Console.WriteLine("      Student Details       ");
            Console.WriteLine("============================");

            Console.WriteLine("Admission Id : " + AdmissionId);
            Console.WriteLine("Name         : " + Name);
            Console.WriteLine("Course       : " + Course);
            Console.WriteLine("Semester     : " + Sem);
            Console.WriteLine("Fees         : " + fees);
            Console.WriteLine("Scholarship  : " + (isEligible ? "Yes" : "No"));
            Console.WriteLine("Final Fees   : " + finalFees);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Student s1 = new Student();

            s1.ReadStudentDetails();
            s1.CheckScholarshipEligibility();
            s1.DisplayStudentDetails();

            Console.ReadKey();
        }
    }
}