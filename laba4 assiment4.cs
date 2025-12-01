using System;

namespace StudentRecord
{
    class Student
    {
        private string name;
        private int id;
        private double gpa;

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public double Gpa
        {
            get { return gpa; }
            set
            {
                if (value >= 0 && value <= 4)
                    gpa = value;
                else
                {
                    Console.WriteLine($"Invalid GPA ({value})! GPA must be between 0 and 4.");
                    gpa = 0;
                }
            }
        }

        public void DisplayRecord()
        {
            Console.WriteLine("---------- Student Record ----------");
            Console.WriteLine($"Name: {name}");
            Console.WriteLine($"ID: {id}");
            Console.WriteLine($"GPA: {gpa}");
            Console.WriteLine("-----------------------------------");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {

            Student student1 = new Student();
            student1.Name = "Ahmad";
            student1.Id = 101;
            student1.Gpa = 3.2;


            Student student2 = new Student();
            student2.Name = "Lana";
            student2.Id = 102;
            student2.Gpa = 6.0;


            student1.DisplayRecord();
            student2.DisplayRecord();


        }
    }
}
