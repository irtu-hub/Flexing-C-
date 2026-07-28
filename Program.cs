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
//class program
//{
//    static void Main(string[] args)
//    {
//        Cat myCat = new Cat();
//        myCat.Name = "Whiskers";
//        myCat.Sleep();
//    }
//    class Animal
//    {
//        public string Name;

//        public void Sleep()
//        {
//            Console.WriteLine($"{Name} is sleeping.");
//        }
//    }

//    class Cat : Animal
//    {
//    }
//}
//using System;

//class Animal
//{
//    public string Name;

//    public Animal(string name)
//    {
//        Name = name;
//        Console.WriteLine($"Animal constructor: {Name}");
//    }
//}

//class Dog : Animal
//{
//    public string Breed;

//    public Dog(string name, string breed)
//        : base(name)
//    {
//        Breed = breed;
//        Console.WriteLine($"Dog constructor: {Breed}");
//    }
//}
//class Person
//{
//    public string Name;

//    public Person(string name)
//    {
//        Name = name;
//        Console.WriteLine("Person constructor");
//    }
//}


//class Student : Person
//{
//    public Student(string name)
//        : base(name)
//    {
//        Console.WriteLine("Student constructor");

//    }
//}
//class Vehicle
//{
//    //public string Brand;
//    public Vehicle(string brand)
//    {
//        Console.WriteLine($"Vehicle: {brand}");
//    }
//}

//class Car : Vehicle
//{
//    public Car(string brand) : base(brand)
//    {
//        Console.WriteLine($"Car created: {brand}");
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        //Vehicle mustang = new Car("Ford");

//    }
//}
//class Animal
//{
//    public void MakeSound()
//    {
//        Console.WriteLine("Some sound");
//    }
//}
//class Dog : Animal
//{
//    public void MakeSound()
//    {
//        Console.WriteLine("Woof");
//    }
//}
//class program
//{
//    static void Main()
//    {

//        Animal animal = new Dog();
//        Dog dog = new Dog();

//        dog.MakeSound();
//    }
//}

//class Shape
//{
//    public virtual void Draw()
//    {
//        Console.WriteLine("Drawing shape");
//    }
//}

//class Circle : Shape
//{
//    public override void Draw()
//    {
//        Console.WriteLine("Drawing circle");
//    }
//}

//class Rectangle : Shape
//{
//    public override void Draw()
//    {
//        Console.WriteLine("Drawing rectangle");
//    }
//}

//class program
//{
//    static void Main(string[] args)
//    {
//        Shape[] shapes = { new Circle(), new Rectangle() };

//        foreach(Shape shape in shapes)
//        {
//            shape.Draw();
//        }
//    }
//}

//class Payment
//{
//    public virtual void pay()
//    {
//        Console.WriteLine("Payment made");
//    }
//}

//class CreditCardPayment : Payment
//{
//    public override void pay()
//    {
//        Console.WriteLine("Payment made using credit card");
//    }
//}

//class paypal : Payment
//{
//    public override void pay()
//    {
//        Console.WriteLine("Payment made using PayPal");
//    }
//}

//class BankTransfer : Payment
//{
//    public override void pay()
//    {
//        Console.WriteLine("Payment made using bank transfer");
//    }
//}

//class program
//{
//    static void Main(string[] args)
//    {
//        Payment[] payments = { new CreditCardPayment(), new paypal(), new BankTransfer() };

//        foreach (Payment payment in payments)
//        {
//            payment.pay();
//        }
//    }
//}

//interface IFly
//{
//    void Fly();
//}

//interface ISwim
//{
//    void Swim();
//}
//class Duck : IFly, ISwim
//{
//    public void Fly()
//    {
//        Console.WriteLine("Duck is flying");
//    }
//    public void Swim()
//    {
//        Console.WriteLine("Duck is swimming");
//    }
//}
//class program
//{
//    static void Main(string[] args)
//    {
//        Duck duck = new Duck(); //Ifly and ISwim interfaces are not implemented, this line will throw an error
//        duck.Fly();
//        duck.Swim();
//    }
//}

//class program
//{
//    static void Main(string[] args)
//    {
//        Divide divider = new Divide();
//        try
//        {
//            int result = divider.divide(10, 2);
//            Console.WriteLine($"Result: {result}");
//        }
//        catch (DivideByZeroException ex)
//        {
//            Console.WriteLine(ex.Message);
//        }
//    }
//}

//class Divide
//{
//    public int divide(int a, int b)
//    {
//        Console.Write("Enter the numerator: ");
//        a = Convert.ToInt32(Console.ReadLine());
//        Console.Write("Enter the denominator: ");
//        b = Convert.ToInt32(Console.ReadLine());
//        //if (b == 0)
//        //{
//        //    throw new DivideByZeroException("Denominator cannot be zero.");
//        //}
//        return a / b;
//    }
//}

//class program
//{
//    static void Main(string[] args)
//    {
//        try
//        {
//            Console.Write("Enter the numerator: ");
//            int a = Convert.ToInt32(Console.ReadLine());
//            Console.Write("Enter the denominator: ");
//            int b = Convert.ToInt32(Console.ReadLine());
//            int result = Divide(a,b);
//            Console.WriteLine($"Result: {result}");
//         }
//        catch(DivideByZeroException e) 
//        { 
//            Console.WriteLine(e.Message);
//        }
//    }
//    static int Divide(int a, int b)
//    {
//        return a / b;
//    }
//}

//using System;

//class Program
//{
//    static void Main()
//    {
//        Console.WriteLine("E");
//        try
//        {
//            Console.WriteLine("A");
//            Test();
//            Console.WriteLine("B");
//        }
//        catch (Exception ex)
//        {
//            Console.WriteLine("C");
//            Console.WriteLine(ex.Message);
//        }

//        finally
//        {
//            Console.WriteLine("D");
//        }

//        Console.WriteLine("G");

//    }

//    static void Test()
//    {
//        Console.WriteLine("F");
//        throw new Exception("Boom!");
//    }
//}
//using System;
//class program
//{
//    static void Main()
//    {
//        TrafficLight signal = TrafficLight.Red;
//        Console.WriteLine(signal);
//        Console.WriteLine((int)signal);

//    }



//}

//enum TrafficLight
//{
//    Red,
//    Yellow,
//    Green
//}

//enum EmployeeRole
//{
//    Developer = 1,
//    Tester = 2,
//    Manager = 3,
//    HR = 4
//}

//class Program
//{
//    static void Main()
//    {
//        Console.WriteLine("Enter a number");
//       int role =  Convert.ToInt32(Console.ReadLine());
//       EmployeeRole role1 = (EmployeeRole)Convert.ToInt32(Console.ReadLine());
//        EmployeeRole value = (EmployeeRole)role;
//        Console.WriteLine(value);
//        Console.WriteLine(role1);

//        //Console.WriteLine((EmployeeRole)Role);
//    }
//}
//enum MedicineType
//{
//    Tablet = 1,
//    Syrup = 2,
//    Injection = 3
//}
//enum InvoiceStatus
//{
//    Pending = 1,
//    Paid = 2,
//    Cancelled = 3
//}
//enum ShipmentStatus
//{
//    Pending = 1,
//    InTransit = 2,
//    Delivered = 3,
//    Returned = 4
//}
//enum UserRole
//{
//    Admin = 1,
//    Doctor = 2,
//    Pharmacist = 3,
//    Patient = 4
//}

//class medicine
//{
//    public MedicineType Dolo650 = MedicineType.Tablet;
//    public MedicineType CoughSyrup = MedicineType.Syrup;
//    public MedicineType Paracetamol = MedicineType.Tablet;
//    public MedicineType Insulin = MedicineType.Injection;


//}
//using System;

//namespace PharmaceuticalERP
//{
//    public enum MedicineType
//    {
//        Tablet = 1,
//        Capsule = 2,
//        Syrup = 3,
//        Injection = 4,
//        Ointment = 5,
//        Drops = 6,
//        Inhaler = 7,
//        Patch = 8,
//        Suppository = 9,
//        Powder = 10
//    }

//    public enum InvoiceStatus
//    {
//        Draft = 0,
//        Pending = 1,
//        Approved = 2,
//        Paid = 3,
//        PartiallyPaid = 4,
//        Overdue = 5,
//        Cancelled = 6,
//        Disputed = 7,
//        Refunded = 8
//    }

//    public enum ShipmentStatus
//    {
//        Pending = 0,
//        Processing = 1,
//        Packed = 2,
//        Shipped = 3,
//        InTransit = 4,
//        OutForDelivery = 5,
//        Delivered = 6,
//        Delayed = 7,
//        FailedDelivery = 8,
//        Returned = 9,
//        Cancelled = 10
//    }

//    public enum UserRole
//    {
//        SystemAdministrator = 100,
//        Pharmacist = 200,
//        WarehouseManager = 300,
//        SalesRepresentative = 400,
//        CustomerService = 500,
//        Accounting = 600,
//        QualityControl = 700,
//        RegulatoryAffairs = 800,
//        ProcurementManager = 900,
//        ViewOnly = 1000
//    }

//    public class Medicine
//    {

//        public int Id { get; set; }
//        public string Name { get; set; }
//        public string GenericName { get; set; }
//        public string Manufacturer { get; set; }
//        public MedicineType Type { get; set; }
//        public decimal Price { get; set; }
//        public int StockQuantity { get; set; }
//        public string BatchNumber { get; set; }
//        public DateTime ExpiryDate { get; set; }
//        public bool RequiresPrescription { get; set; }
//        public string DosageStrength { get; set; }
//        public string StorageConditions { get; set; }

//        public Medicine()
//        {
//            Id = GenerateId();
//        }

//        public Medicine(string name, string genericName, string manufacturer,
//                       MedicineType type, decimal price, int stockQuantity,
//                       string batchNumber, DateTime expiryDate, bool requiresPrescription,
//                       string dosageStrength, string storageConditions)
//        {
//            Id = GenerateId();
//            Name = name;
//            GenericName = genericName;
//            Manufacturer = manufacturer;
//            Type = type;
//            Price = price;
//            StockQuantity = stockQuantity;
//            BatchNumber = batchNumber;
//            ExpiryDate = expiryDate;
//            RequiresPrescription = requiresPrescription;
//            DosageStrength = dosageStrength;
//            StorageConditions = storageConditions;
//        }

//        private static int _nextId = 1;
//        private int GenerateId()
//        {
//            return _nextId++;
//        }

//        public bool IsInStock()
//        {
//            return StockQuantity > 0;
//        }

//        public bool IsExpired()
//        {
//            return DateTime.Now > ExpiryDate;
//        }

//        public bool ReduceStock(int quantity)
//        {
//            if (quantity <= 0)
//                return false;

//            if (StockQuantity >= quantity)
//            {
//                StockQuantity -= quantity;
//                return true;
//            }
//            return false;
//        }

//        public void IncreaseStock(int quantity)
//        {
//            if (quantity > 0)
//                StockQuantity += quantity;
//        }


//        public override string ToString()
//        {
//            return $"Medicine: {Name} ({GenericName}) - Type: {Type} - Stock: {StockQuantity} units - Price: ${Price:F2}";
//        }
//    }


//    class Program
//    {
//        static void Main(string[] args)
//        {

//            Medicine medicine1 = new Medicine(
//                "Paracetamol",
//                "Acetaminophen",
//                "PharmaCorp",
//                MedicineType.Tablet,
//                5.99m,
//                1000,
//                "BATCH-2024-001",
//                new DateTime(2026, 12, 31),
//                false,
//                "500mg",
//                "Store below 30°C"
//            );

//            Medicine medicine2 = new Medicine(
//                "Amoxicillin",
//                "Amoxicillin Trihydrate",
//                "MediPharm",
//                MedicineType.Capsule,
//                12.50m,
//                500,
//                "BATCH-2024-045",
//                new DateTime(2025, 8, 15),
//                true,
//                "250mg",
//                "Store in cool, dry place"
//            );

//            Medicine medicine3 = new Medicine(
//                "Cough Syrup",
//                "Dextromethorphan",
//                "HealthCare Inc",
//                MedicineType.Syrup,
//                8.75m,
//                200,
//                "BATCH-2024-089",
//                new DateTime(2025, 6, 30),
//                false,
//                "15mg/5ml",
//                "Refrigerate after opening"
//            );


//            Console.WriteLine("=== Pharmaceutical ERP System ===");
//            Console.WriteLine(medicine1);
//            Console.WriteLine($"Expired: {medicine1.IsExpired()}");
//            Console.WriteLine($"In Stock: {medicine1.IsInStock()}");
//            Console.WriteLine($"Requires Prescription: {medicine1.RequiresPrescription}");
//            Console.WriteLine();

//            Console.WriteLine(medicine2);
//            Console.WriteLine($"Expired: {medicine2.IsExpired()}");
//            Console.WriteLine($"In Stock: {medicine2.IsInStock()}");
//            Console.WriteLine($"Requires Prescription: {medicine2.RequiresPrescription}");
//            Console.WriteLine();

//            Console.WriteLine(medicine3);
//            Console.WriteLine($"Expired: {medicine3.IsExpired()}");
//            Console.WriteLine($"In Stock: {medicine3.IsInStock()}");
//            Console.WriteLine($"Requires Prescription: {medicine3.RequiresPrescription}");
//            Console.WriteLine();


//            Console.WriteLine("=== Status Examples ===");
//            Console.WriteLine($"Current Invoice Status: {InvoiceStatus.Pending} ({(int)InvoiceStatus.Pending})");
//            Console.WriteLine($"Current Shipment Status: {ShipmentStatus.InTransit} ({(int)ShipmentStatus.InTransit})");
//            Console.WriteLine($"Current User Role: {UserRole.Pharmacist} ({(int)UserRole.Pharmacist})");
//            Console.WriteLine();


//            Console.WriteLine("=== Enum Validation ===");
//            UserRole role = UserRole.WarehouseManager;
//            if (role == UserRole.WarehouseManager || role == UserRole.SystemAdministrator)
//            {
//                Console.WriteLine($"User with role {role} has warehouse access.");
//            }


//            Console.WriteLine("\n=== Stock Management ===");
//            Console.WriteLine($"Current stock for {medicine1.Name}: {medicine1.StockQuantity}");
//            if (medicine1.ReduceStock(10))
//            {
//                Console.WriteLine($"Reduced stock by 10. New stock: {medicine1.StockQuantity}");
//            }

//            Console.WriteLine("\nPress any key to exit...");
//            Console.ReadKey();
//        }
//    }
//}

//class InvalidAgeException : Exception
//{
//    public string Message;
//    public InvalidAgeException(string message) : base(message)
//    {
//        Message = message;
//    }
//}

//class program
//{
//    static void Main(string[] args)
//    {
//        try
//        {
//            Console.Write("Enter your age: ");
//            int age = Convert.ToInt32(Console.ReadLine());
//            if (age < 18)
//            {
//                throw new InvalidAgeException("Age must be 18 or older.");
//            }
//        }
//        catch (InvalidAgeException ex)
//        {
//            Console.WriteLine($"InvalidAgeException: {ex.Message}");
//        }
//    }
//}
//class InsufficientStockException: Exception
//{
//    public string ProductName { get; }
//    public int RequestedQuantity { get; }
//    public int AvailableQuantity { get; }

//    public InsufficientStockException(string productName, int requestedQuantity, int availableQuantity)
//        : base($"Insufficient stock for {productName}. Requested: {requestedQuantity}, Available: {availableQuantity}")
//    {
//        ProductName = productName;
//        RequestedQuantity = requestedQuantity;
//        AvailableQuantity = availableQuantity;
//    }
//}

//class program
//{
//    static void Main(string[] args)
//    {
//        try
//        {
//            string productName = "Laptop";
//            int requestedQuantity = 5;
//            int availableQuantity = 3;
//            if (requestedQuantity > availableQuantity)
//            {
//                throw new InsufficientStockException(productName, requestedQuantity, availableQuantity);
//            }
//        }
//        catch (InsufficientStockException ex)
//        {
//            Console.WriteLine(ex.Message);
//        }
//    }
//}

//class program
//{
//    static void Main(string[] args)
//    {
//        int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
//        int sum = 0;
//        int largestNumber = 0;
//        for (int i = 0; i < numbers.Length; i++)
//        {
//            sum += numbers[i];
//            if(largestNumber<numbers[i])
//            {
//                largestNumber = numbers[i];
//            }
//        }
//        Console.WriteLine(sum);
//        double Average = sum / numbers.Length;
//        Console.WriteLine(Average);
//        Console.WriteLine(largestNumber);


//    }
//}
//class program
//{
//    static void Main(string[] args)
//    {
//        Console.WriteLine("How many students do you want to enter?");
//        int n = Convert.ToInt32(Console.ReadLine());
//        int[] marks = new int[n];
//        for (int i = 0; i < n; i++)
//        {
//            Console.WriteLine($"Enter marks for student {i + 1}:");
//            marks[i] = Convert.ToInt32(Console.ReadLine());
//        }
//        int HighestMarks = 0;
//        int LowestMarks = 100;
//        int sum = 0;
//        for (int i = 0; i < marks.Length; i++)
//        {
//            sum += marks[i];
//            if (HighestMarks < marks[i])
//            {
//                HighestMarks = marks[i];
//            }
//            if(LowestMarks > marks[i])
//            {
//                LowestMarks = marks[i];
//            }
//        }
//        Console.WriteLine(HighestMarks);
//        Console.WriteLine(LowestMarks);
//        double AverageMarks = (double)sum/ marks.Length;
//        Console.WriteLine(AverageMarks);
//    }
//}

class program
{
    static void Main()
    {
        int[][] SubjectMarks =
        {
            new int[] { 85, 90, 78 },
            new int[] { 38, 68, 45, 70 },
            new int[] { 66 },
            new int[] { 55, 60 }
        };

        foreach (int[] studentMark in SubjectMarks)
        {
            Console.WriteLine(string.Join(", ", studentMark));
        }
        for(int i = 0; i < SubjectMarks.Length; i++)
        {
            Console.WriteLine($"Student {i + 1}: {string.Join("\n ", SubjectMarks[i])}");
        }
    }
}


