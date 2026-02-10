/*
================================================================================
                         COMPLETE C# LANGUAGE COURSE
                     BASIC → INTERMEDIATE → ADVANCED
                 (Learn by reading COMMENTS + CODE)

 HOW TO RUN:
 - Using .NET SDK:
   dotnet new console -n CSharpCourse
   Replace Program.cs with this file
   dotnet run
================================================================================
*/

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

// =============================================================================
//                              MAIN PROGRAM
// =============================================================================
class Program
{
    /*
    ============================================================================
                                MAIN METHOD
    - Entry point of C# program
    ============================================================================
    */
    static void Main(string[] args)
    {
        Console.WriteLine("========= C# FULL COURSE START =========\n");

        // ---------------------------------------------------------------------
        // 1️⃣ VARIABLES & DATA TYPES
        // ---------------------------------------------------------------------
        int age = 20;                // integer
        double marks = 88.75;        // double
        char grade = 'A';            // character
        bool isStudent = true;       // boolean
        string name = "Bhanu";       // string (reference type)

        Console.WriteLine($"Name: {name}");
        Console.WriteLine($"Age: {age}");
        Console.WriteLine($"Marks: {marks}");
        Console.WriteLine($"Grade: {grade}");
        Console.WriteLine($"Is Student: {isStudent}");

        // ---------------------------------------------------------------------
        // 2️⃣ INPUT / OUTPUT
        // ---------------------------------------------------------------------
        Console.Write("\nEnter your city: ");
        string city = Console.ReadLine();
        Console.WriteLine($"City: {city}");

        // ---------------------------------------------------------------------
        // 3️⃣ OPERATORS
        // ---------------------------------------------------------------------
        int a = 10, b = 3;
        Console.WriteLine("\nOperators:");
        Console.WriteLine(a + b);    // arithmetic
        Console.WriteLine(a > b);    // relational
        Console.WriteLine(a == b);   // equality

        // ---------------------------------------------------------------------
        // 4️⃣ CONDITIONAL STATEMENTS
        // ---------------------------------------------------------------------
        if (marks >= 90)
            Console.WriteLine("Excellent");
        else if (marks >= 60)
            Console.WriteLine("Good");
        else
            Console.WriteLine("Fail");

        // Switch (modern C#)
        switch (grade)
        {
            case 'A':
                Console.WriteLine("Top Grade");
                break;
            case 'B':
                Console.WriteLine("Average");
                break;
            default:
                Console.WriteLine("Needs Improvement");
                break;
        }

        // ---------------------------------------------------------------------
        // 5️⃣ LOOPS
        // ---------------------------------------------------------------------
        Console.WriteLine("\nFor Loop:");
        for (int i = 1; i <= 5; i++)
            Console.Write(i + " ");

        Console.WriteLine("\n\nWhile Loop:");
        int i2 = 1;
        while (i2 <= 3)
        {
            Console.WriteLine(i2);
            i2++;
        }

        Console.WriteLine("\nDo-While Loop:");
        int i3 = 1;
        do
        {
            Console.WriteLine(i3);
            i3++;
        } while (i3 <= 2);

        // ---------------------------------------------------------------------
        // 6️⃣ ARRAYS
        // ---------------------------------------------------------------------
        int[] numbers = { 10, 20, 30, 40 };
        Console.WriteLine("\nArray:");
        foreach (int n in numbers)
            Console.WriteLine(n);

        // ---------------------------------------------------------------------
        // 7️⃣ METHODS
        // ---------------------------------------------------------------------
        Console.WriteLine("\nAdd: " + Add(5, 10));
        Console.WriteLine("Overloaded Add: " + Add(1, 2, 3));

        // ---------------------------------------------------------------------
        // 8️⃣ CLASS & OBJECT
        // ---------------------------------------------------------------------
        Student s1 = new Student("Bhanu", 20);
        s1.Display();

        // ---------------------------------------------------------------------
        // 9️⃣ INHERITANCE & POLYMORPHISM
        // ---------------------------------------------------------------------
        Person p = new CollegeStudent("Bhanu", 20, "GIOE");
        p.Display();   // runtime polymorphism

        // ---------------------------------------------------------------------
        // 🔟 ENCAPSULATION
        // ---------------------------------------------------------------------
        BankAccount acc = new BankAccount();
        acc.Balance = 5000;
        Console.WriteLine("Balance: " + acc.Balance);

        // ---------------------------------------------------------------------
        // 1️⃣1️⃣ INTERFACES
        // ---------------------------------------------------------------------
        IPayment pay;
        pay = new UPI();
        pay.Pay(1000);

        pay = new Card();
        pay.Pay(2000);

        // ---------------------------------------------------------------------
        // 1️⃣2️⃣ COLLECTIONS
        // ---------------------------------------------------------------------
        List<string> list = new List<string> { "Java", "C#", "C++" };
        Console.WriteLine("\nList:");
        list.ForEach(x => Console.WriteLine(x));

        Dictionary<int, string> map = new Dictionary<int, string>();
        map[1] = "One";
        map[2] = "Two";

        Console.WriteLine("\nDictionary:");
        foreach (var item in map)
            Console.WriteLine($"{item.Key} -> {item.Value}");

        // ---------------------------------------------------------------------
        // 1️⃣3️⃣ EXCEPTION HANDLING
        // ---------------------------------------------------------------------
        try
        {
            int x = 10 / 0;
        }
        catch (Exception e)
        {
            Console.WriteLine("Exception: " + e.Message);
        }
        finally
        {
            Console.WriteLine("Finally block executed");
        }

        // ---------------------------------------------------------------------
        // 1️⃣4️⃣ FILE HANDLING
        // ---------------------------------------------------------------------
        File.WriteAllText("demo.txt", "Hello from C# file handling");

        string fileData = File.ReadAllText("demo.txt");
        Console.WriteLine("\nFile Content:");
        Console.WriteLine(fileData);

        // ---------------------------------------------------------------------
        // 1️⃣5️⃣ LINQ (ADVANCED)
        // ---------------------------------------------------------------------
        var filtered = list.Where(x => x.StartsWith("C"));
        Console.WriteLine("\nLINQ Result:");
        foreach (var item in filtered)
            Console.WriteLine(item);

        // ---------------------------------------------------------------------
        // 1️⃣6️⃣ ASYNC & TASK (ADVANCED)
        // ---------------------------------------------------------------------
        Task task = Task.Run(() =>
        {
            Thread.Sleep(500);
            Console.WriteLine("\nAsync Task Running");
        });
        task.Wait();

        // ---------------------------------------------------------------------
        // 1️⃣7️⃣ DELEGATE & LAMBDA
        // ---------------------------------------------------------------------
        MathOperation op = (x, y) => x + y;
        Console.WriteLine("Delegate Result: " + op(5, 5));

        Console.WriteLine("\n========= C# FULL COURSE END =========");
    }

    // -------------------------------------------------------------------------
    // METHODS
    // -------------------------------------------------------------------------
    static int Add(int a, int b)
    {
        return a + b;
    }

    static int Add(int a, int b, int c)
    {
        return a + b + c;
    }
}

// =============================================================================
//                              OOP CLASSES
// =============================================================================
class Student
{
    public string Name;
    public int Age;

    public Student(string name, int age)
    {
        Name = name;
        Age = age;
    }

    public void Display()
    {
        Console.WriteLine($"Student: {Name}, {Age}");
    }
}

class Person
{
    protected string Name;
    protected int Age;

    public Person(string name, int age)
    {
        Name = name;
        Age = age;
    }

    public virtual void Display()
    {
        Console.WriteLine($"Person: {Name}");
    }
}

class CollegeStudent : Person
{
    string College;

    public CollegeStudent(string name, int age, string college)
        : base(name, age)
    {
        College = college;
    }

    public override void Display()
    {
        Console.WriteLine($"{Name} studies at {College}");
    }
}

// =============================================================================
//                              ENCAPSULATION
// =============================================================================
class BankAccount
{
    private int balance;

    public int Balance
    {
        get { return balance; }
        set { balance = value; }
    }
}

// =============================================================================
//                              INTERFACES
// =============================================================================
interface IPayment
{
    void Pay(int amount);
}

class UPI : IPayment
{
    public void Pay(int amount)
    {
        Console.WriteLine("Paid via UPI: " + amount);
    }
}

class Card : IPayment
{
    public void Pay(int amount)
    {
        Console.WriteLine("Paid via Card: " + amount);
    }
}

// =============================================================================
//                              DELEGATES
// =============================================================================
delegate int MathOperation(int a, int b);
