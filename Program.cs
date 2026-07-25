//namespace DelegateExample
//{
//    class Program
//    {
//        delegate void NotifyDelegate(string message);

//        static void Main(string[] args)
//        {
//            //Log log = new Log();
//            ////NotifyDelegate notifyDelegate = new NotifyDelegate();
//            //NotifyDelegate notifyDelegate1 = new NotifyDelegate(log.LogToScreen);
//            //notifyDelegate1 = notifyDelegate1 + log.LogToFile;
//            //notifyDelegate1("This is a test message.");
//            //ProcessNotification(log.LogToScreen, "This is another test message.");
//            //ProcessNotification(notifyDelegate1, "This is yet another test message.");
//           //Employee emp = new Employee();
//           // emp.Name = "John Doe";
//           // Employee.Print(emp.Name);
//           // emp.Printf();
//        }

//        class Employee
//        {
//            public string Name;

//            public void Printf()
//            {

//                Console.WriteLine(Name);
//            }

//            public static void Print(string name)
//            {

//                Console.WriteLine(name);
//            }
//        }

//        static void ProcessNotification(NotifyDelegate notifyDelegate, string message)
//        {
//            notifyDelegate(message);
//        }
//        class Log
//        {
//            public void LogToScreen(string message)
//            {
//                Console.WriteLine($"Log to screen: {message}");
//            }

//            public void LogToFile(string message)
//            {
//                // Simulate logging to a file
//                Console.WriteLine($"Log to file: {message}");
//            }

//            public void fart(string message)
//            { 
//                Console.WriteLine("farted");
//             }
//        }
//    }
//}
//irectory.Exists(startPath))
//        {using System;
//using System.IO;

//class Program
//{
//    static void Main()
//    {
//        // Replace with any folder path on your machine
//        string startPath = @"C:\Users\Zms\Documents";

//        if (D
//            int totalFiles = CountFilesRecursive(startPath);
//            Console.WriteLine($"Total files found: {totalFiles}");
//        }
//        else
//        {
//            Console.WriteLine("Directory does not exist.");
//        }
//    }

//    // The Recursive Method
//    static int CountFilesRecursive(string folderPath)
//    {
//        int fileCount = 0;

//        try
//        {
//            // 1. Base work: Count files in the CURRENT folder
//            string[] files = Directory.GetFiles(folderPath);
//            fileCount += files.Length;

//            // 2. Recursive step: Look for subfolders and call itself!
//            string[] subfolders = Directory.GetDirectories(folderPath);
//            foreach (string subfolder in subfolders)
//            {
//                // The function calls ITSELF for each subfolder
//                fileCount += CountFilesRecursive(subfolder);
//            }
//        }
//        catch (UnauthorizedAccessException)
//        {
//            // Skip folders you don't have permission to open (e.g., System folders)
//        }

//        return fileCount;
//    }
//}

//class program
//{
//    class Student
//    {
//        public string Name;
//    }

//    static void Change(Student s)
//    {
//        s = new Student();
//        s.Name = "John";
//    }

//    static void Main(string[] args)
//    {
//        Student student = new Student();
//       ; // Output: null
//        student.Name = "Alice";
//        Change(student);
//        Console.WriteLine(student.Name); // Output: Alice
//    }
//}


//class program
//{
//    static void Main(string[] args)
//    {
//        Rectangle r1;
//        r1.Width = 5;
//        r1.Height = 10;
//        Rectangle r2;
//        r2 = r1; // Copy the values of r1 into r2
//        r2.Width = 100;

//        Console.WriteLine(r1.Width);
//        Console.WriteLine(r2.Width);
//        Console.WriteLine(r1.Area());
//        RectangleClass rc1 = new RectangleClass();
//        rc1.Width = 5;
//        rc1.Height = 10;
//        RectangleClass rc2 = rc1; // Copy the reference of rc1 into rc2
//        rc2.Width = 100;
//        Console.WriteLine(rc1.Width);

//    }
//}
//public struct Rectangle
//    {
//        public int Width;
//        public int Height;
//    public int Area()
//    {
//        return Width * Height;
//    }
//}
//public class RectangleClass
//{
//    public int Width;
//    public int Height;
//}

//class program
//{
//    static void Main(string[] args)
//    {
//        bankaccount sudheer = new bankaccount("sudheer", 0);
//        sudheer.owner = "shyam";
//        sudheer.deposit(100);
//        sudheer.deposit(250);
//        sudheer.deposit(50);
//        sudheer.display();
//    }
//    class bankaccount
//    {
//        public string owner;
//        public double balance;

//        public bankaccount(string Owner, double Balance)
//        {
//           balance = Balance;
//            owner = Owner;
//        }

//        public void deposit(double amount)
//        {
//            balance += amount;
//        }

//        public void display()
//        {
//            Console.WriteLine($"{owner}, {balance}");
//        }
//    }
//}
//class program
//{
//    static void Main(string[] args)
//    {
//        Book book1 = new Book("The Great Gatsby");
//        Book book2 = new Book("1984");
//        Console.WriteLine(book1.Title);
//        Console.WriteLine(book2.Title);
//    }
//}
//class Book
//{
//    public string Title;

//    public Book(string title)
//    {
//        Title = title;
//    }
//}

//using System;

//class Employee
//{
//    public string Name;

//    public Employee(string name)
//    {
//        this.Name = name;
//    }

//    public void Introduce()
//    {
//        Console.WriteLine($"Hello, I'm {this.Name}");
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Employee emp = new Employee("Irteza");

//        emp.Introduce();
//    }
//}

//class program
//{
//    static void Main(string[] args)
//    {
//        Counter counter = new Counter();
//        counter.Increment();
//        Counter counter2 = new Counter();
//        counter.Increment();
//        Console.WriteLine($"Counter Value: {counter.Value}");
//        Console.WriteLine($"Counter2 Value: {counter2.Value}");
//    }
//    class Counter
//    {
//        public int Value;


//        public void Increment()
//        {
//            this.Value++;
//        }
//    }
//}

//class program
//{
//    static void Main(string[] args)
//    {

//        //Circle.Pi = 6.78672;
//        //Console.WriteLine(Circle.Pi);
//    }
//    class Circle
//    {
//        public double Radius;

//        static double Pi
//        {
//            get
//            {                 return 3.14159;}
//        }



//        public double Area()
//        {
//            return Pi * Radius * Radius;
//        }
//    }
//}

//class program
//{
//    static void Main(string[] args)
//    {
//        TemperatureConverter.CelsiusToFahrenheit(25);
//        TemperatureConverter.FahrenheitToCelsius(77);

//    }

//    class TemperatureConverter
//    {

//        public static void CelsiusToFahrenheit(double celsius)
//        {
//            double fahrenheit = (celsius * 9 / 5) + 32;
//            Console.WriteLine($"{celsius}°C is {fahrenheit}°F");
//        }

//        public static void FahrenheitToCelsius(double fahrenheit)
//        {
//            double celsius = (fahrenheit - 32) * 5 / 9;
//            Console.WriteLine($"{fahrenheit}°F is {celsius}°C");
//        }
//    }
//}
class program
{
    
}