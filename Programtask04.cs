using System;

namespace Task04
{
    class Student
    {
        string name;
        int age;
        double grade;

        public const string universityName = "Yarmouk University";

        public static int studentCount = 0;

        public Student(string name, int age, double grade)
        {
            this.name = name;
            this.age = age;
            this.grade = grade;
            studentCount++;
        }

        public void DisplayInfo()
        {
            Console.WriteLine("Name: " + name);
            Console.WriteLine("Age: " + age);
            Console.WriteLine("Grade: " + grade);
            Console.WriteLine("University: " + universityName);
            Console.WriteLine("Status: " + (IsPassed() ? "Passed" : "Failed"));
        }

        public void UpdateGrade(double newGrade)
        {
            grade = newGrade;
        }

        public bool IsPassed()
        {
            return grade >= 50;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Student s1 = new Student("Ahmad", 20, 85);
            Student s2 = new Student("Sara", 19, 92.5);
            Student s3 = new Student("Omar", 21, 45);

            Console.WriteLine("===== Student Information =====");
            s1.DisplayInfo();
            Console.WriteLine();
            s2.DisplayInfo();
            Console.WriteLine();
            s3.DisplayInfo();

            Console.WriteLine();
            Console.WriteLine("===== After Updating Omar's Grade =====");
            s3.UpdateGrade(65);
            s3.DisplayInfo();

            Console.WriteLine();
            Console.WriteLine("Total number of students: " + Student.studentCount);

            Console.ReadLine(); 
        }
    }
}