using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Part 1: Student Names 
        List<string> students = new List<string>();

        for (int i = 1; i <= 5; i++)
        {
            Console.Write($"Enter student name {i}: ");
            string name = Console.ReadLine().Trim().ToUpper();
            students.Add(name);
        }


        // Part 2: Search Student  
        Console.Write("\nEnter a name to search: ");
        string search = Console.ReadLine().Trim().ToUpper();

        if (students.Contains(search))
            Console.WriteLine("Student Found");
        else
            Console.WriteLine("Student Not Found");


        // Part 3: Remove Student     
        Console.Write("\nEnter a name to remove: ");
        string remove = Console.ReadLine().Trim().ToUpper();

        if (students.Contains(remove))
        {
            students.Remove(remove);
            Console.WriteLine("Student removed.");
        }
        else
        {
            Console.WriteLine("Student not found, nothing removed.");
        }


        // Part 4: Sorting 
        students.Sort();
        Console.WriteLine("\nSTUDENTS:");
        foreach (string s in students)
            Console.WriteLine("- " + s);


        // Part 5: Skills Processing 
        Console.Write("\nEnter skills (comma separated): ");
        string input = Console.ReadLine();
        string[] skills = input.Split(',');

        Console.WriteLine("\nSkills:");
        foreach (string skill in skills)
            Console.WriteLine("- " + skill.Trim());


        // Part 6: Grades System (2D Array) 
        int[,] grades = new int[3, 3];
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                Console.Write($"Enter grade for student {i + 1}, subject {j + 1}: ");
                grades[i, j] = Convert.ToInt32(Console.ReadLine());
            }
        }
        
        Console.WriteLine("\nGrades:");
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
                Console.Write(grades[i, j] + "\t");
            Console.WriteLine();
        }

        // Modify one grade manually
        grades[0, 0] = 95;
        Console.WriteLine("\nGrades after modification (student 1, subject 1 = 95):");
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
                Console.Write(grades[i, j] + "\t");
            Console.WriteLine();
        }



        // Part 7: String Comparison
        Console.Write("\nEnter admin password: ");
        string password = Console.ReadLine();

        if (password == "ADMIN123")
            Console.WriteLine("Access Granted");
        else
            Console.WriteLine("Access Denied");
    }


  
}