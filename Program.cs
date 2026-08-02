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
//class Program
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

//class Program
//{
//    static void Main()
//    {
//        int[][] SubjectMarks =
//        {
//            new int[] { 85, 90, 78 },
//            new int[] { 38, 68, 45, 70 },
//            new int[] { 66 },
//            new int[] { 55, 60 }
//        };

//        foreach (int[] studentMark in SubjectMarks)
//        {
//            Console.WriteLine(string.Join(", ", studentMark));
//        }
//        for(int i = 0; i < SubjectMarks.Length; i++)
//        {
//            Console.WriteLine($"Student {i + 1}: {string.Join("\n ", SubjectMarks[i])}");
//        }
//    }
//}

//using System.Collections;

//class Program
//{
//    static void Main(string[] args)
//    {
//        ArrayList item = new ArrayList();
//        item.Add("Apple");
//        item.Add("10");
//        item.Add(20);
//        item.Add(true);
//        item.Add(10);

//        //for(int i = 0; i < item.Count; i++)
//        //{
//        //    Console.WriteLine(item[i].GetType());
//        //}
//        foreach (var items in item)
//        {
//            Console.WriteLine(items.GetType());
//        }
//    }
//}
//using System.Collections;
//class Program
//{
//    static void Main(string[] args)
//    {

//        Print(true);
//        Print(3322.5);
//        Print(10);
//        Print("Hello");

//    }

//    static void Print<T>(T value)
//    {

//        Console.WriteLine(value);

//    }
//}

//class Pair<T1, T2>
//{
//    public T1 First { get; set; }
//    public T2 Second { get; set; }

//    public void Print()
//    {
//        Console.WriteLine($"First: {First}, Second: {Second}");
//    }
//}

//class program
//{
//    static void Main(string[] args)
//    {

//        Pair<int, string> medicine = new Pair<int, string>();

//        medicine.First = 1001;
//        medicine.Second = "Paracetamol";
//        Pair<string, decimal> product = new Pair<string, decimal>();
//        product.First = "Invoice-001";
//        product.Second = 250.75m;
//        medicine.Print();
//        product.Print();
//    }

//}

//class Program
//{
//    static void Main(string[] args)
//    {
//        List<int> names = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

//        for (int i = 0; i < names.Count; i++)
//        {
//            if (names[i] % 2 == 0)
//            {
//                names.RemoveAt(i);
//            }
//        }

//        foreach (var n in names)
//        {
//            Console.WriteLine(n);


//            //names.Add("Alice");
//            //names.AddRange(new string[] { "Bob", "Charlie" });

//            //foreach (var name in names)
//            //{
//            //    Console.WriteLine(name);
//            //}
//            //Console.WriteLine($"Total names: {names.Count}");

//        }


//    }

//}

//class Product
//{
//    public string Name { get; set; }
//    public decimal Price { get; set; }
//}

//class program
//{
//    static void Main()
//    {

//        List<Product> products = new List<Product>()
//        {
//            new Product {Name = "Laptop", Price = 99 },
//            new Product { Name = "Mouse", Price = 25 },
//            new Product { Name = "Keyboard", Price = 75 },
//            new Product { Name = "Monitor", Price = 249 },
//            new Product { Name = "Headphones", Price = 89 }
//        };

//        foreach (Product product in products)
//        {
//            Console.WriteLine($"Product Name:{product.Name}, Product Price:{product.Price}");

//        }
//        Product foundProduct = null;
//        string SearchProduct = "Mouse";
//        foreach (Product product in products)
//        {
//            if (product.Name.ToLower() == SearchProduct.ToLower())
//            {
//                foundProduct = product;
//                break;
//                    }

//        }
//        Console.WriteLine($"Your product {foundProduct.Name} is found!!");


//        string productToRemove = "Keyboard";
//        Product RemovedProduct = null;
//        foreach (Product product in products)
//        {
//            if (product.Name.ToLower() == productToRemove.ToLower())
//            {
//                RemovedProduct = product;
//                break;
//            }


//        }
//        products.Remove(RemovedProduct);
//        Console.WriteLine($"Your requested Product{RemovedProduct.Name} is removed!!");
//            Console.WriteLine("Updated List");
//        foreach (Product product in products)
//        {
//            Console.WriteLine($"Product Name:{product.Name}, Product Price:{product.Price}");

//        }
//    }
//}
//class Program
//{
//    static void Main()
//    {
//        Dictionary<string, string> Countries = new Dictionary<string, string>();
//        Countries.Add("OM", "Oman");
//        Countries.Add("IN", "India");
//        Countries.Add("US", "United States");
//        Console.WriteLine(Countries["OM"]);
//        Countries.TryGetValue("OM", out string name);
//        Console.WriteLine(name);
//    }
//}


//class program
//{
//    static void Main()
//    {
//        Dictionary<int, string> Students = new Dictionary<int, string>()
//        {
//           [101] = "Irteza",
//           [102] = "rakesh",
//            [103] = "John",
//            [104] = "Harry",
//            [105] = "Abdul"
//        };

//        Console.WriteLine("Enter User ID");
//        int ID = Convert.ToInt32(Console.ReadLine());
//        if (Students.TryGetValue(ID, out string name))
//        {
//            Console.WriteLine(name);
//        }
//        else
//        {
//            Console.WriteLine("Student not found"); 
//        }

//    }
//}

//class Product
//{
//    public int Id { get; set; }
//    public string Name { get; set; } = "";
//    public decimal Price { get; set; }
//}

//class Program
//{
//    static void Main()
//    {
//        Dictionary<int, Product> products = new Dictionary<int, Product>()
//        {
//            [0] = new Product { Id = 100, Name = "Dettol", Price = 60 },
//            [1] = new Product { Id = 101, Name = "Fry", Price = 100 },
//            [2] = new Product { Id = 102, Name = "Luxor", Price = 150 },
//            [3] = new Product { Id = 103, Name = "Santhoor", Price = 120 },
//        };
//        int ID = Convert.ToInt32(Console.ReadLine());

//        foreach (Product product in products.Values )
//        {
//            if (product.Id == ID)
//            {
//                Console.WriteLine(product.Name);
//            }




//    }
//}

//class Program
// {
//    static void Main(string[] args)
//    {
//        HashSet<int> values = new HashSet<int>();
//        values.Add(10);
//        values.Add(20);
//        values.Add(10);
//        values.Add(30);
//        values.Add(20);
//        Console.WriteLine(values.Count());
//        foreach (int value in values)
//        {
//            Console.WriteLine(value);
//        }
//    }
// }

//class Program
//{
//    static void Main(string[] args)
//    {
//        Console.WriteLine("enter 10 names");
//        HashSet<string> names = new HashSet<string>();
//        for (int i = 1; i <= 10; i++)
//        {

//            names.Add(Console.ReadLine());
//        }
//        foreach (string name in names)
//        {
//            Console.WriteLine(name);
//        }

//    }
//}
//using System;
//using System.Collections.Generic;

//class Program
//{
//    static void Main(string[] args)
//    {
//        Console.WriteLine("Please enter 10 unique names:");

//        HashSet<string> names = new HashSet<string>();

//        while (names.Count < 10)
//        {
//            Console.Write($"Name {names.Count + 1}: ");
//            string input = Console.ReadLine();

//            if (!string.IsNullOrWhiteSpace(input))
//            {
//                names.Add(input);
//            }
//        }

//        Console.WriteLine("\nHere is your list of unique names:");
//        foreach (string name in names)
//        {
//            Console.WriteLine(name);
//            Console.ReadLine();
//        }
//    }
//}
//class Patient
//{
//    public string NationalId { get; set; } = "";
//    public string Name { get; set; } = "";
//}

//class Program
//{
//    static void Main()
//    {
//        HashSet<string> NRegdIds = new HashSet<string>();
//        List<Patient> patient = new List<Patient>();

//        bool Again = true;
//        while (Again)
//        {
//            Console.WriteLine("Enter National ID");
//            string ID = Console.ReadLine();

//            if (NRegdIds.Add(ID))
//            {

//                NRegdIds.Add(ID);
//                Console.WriteLine("enter patient name");
//                string name = Console.ReadLine();

//                patient.Add(new Patient() { NationalId = ID, Name = name });


//            }
//            else
//            {
//                Console.WriteLine("Duplicate patient registration detected.");

//            }
//            Again = again();
//        }

//    }

//        //HashSet<Patient> list = new HashSet<Patient>()
//        //{ new Patient(){NationalId= "om545", Name = "Khalid" },
//        //{new Patient() {NationalId = "om556", Name = "Asim" } 
//        public static bool again()
//    { 

//        Console.WriteLine("want to add more Patients");
//        if (Console.ReadLine() == "yes")
//        {
//            return true;

//        }
//        else return false;
//    }


//    }

//class Program
//{
//    static void Main()
//    {
//        Queue<string> names = new Queue<string>();
//        names.Enqueue("Ali");
//        names.Enqueue("John");
//        names.Enqueue("Owais");
//        names.Enqueue("Koushik");

//        while (names.Count > 0)
//        {
//            names.Dequeue();
//            Console.WriteLine("Remaining names");
//            foreach (var name in names)
//            {
//                Console.WriteLine(name);
//            }
//        }


//    }
//}

//class Patient
//{
//    public int TokenNumber { get; set; }
//    public string Name { get; set; } = "";
//}

//class Program
//{
//    static void Main(string[] args)
//    {
//        Queue<string> patient = new Queue<string>();
//        patient.Enqueue("Ali");
//        patient.Enqueue("John");
//        patient.Enqueue("Owais");
//        patient.Enqueue("Koushik");
//        while (patient.Count > 0)
//        {
//            string currentPatient = patient.Dequeue();
//            Console.WriteLine($"Patient {currentPatient}, it's your turn.");

//            if (patient.TryPeek(out string nextPatient))
//            {
//                Console.WriteLine($"Next Patient, please get ready: {nextPatient}");
//            }
//            else
//            {
//                Console.WriteLine("No more patients waiting in queue.");
//            }

//            Console.ReadLine();
//            Console.WriteLine();
//        }
//    }
//}

//delegate void MessagePrinter(string message);

//class printing
//{
//    public static void PrintUpper(string message)
//    {
//        Console.WriteLine(message.ToUpper());
//    }

//    public static void PrintLower(string message) { Console.WriteLine(message.ToLower()); }

//}
//class Program
//{

//    static void Main(string[] args)
//    {
//        MessagePrinter print = printing.PrintUpper;
//        print("bombing in house is dangerous");
//        print = printing.PrintLower;
//        print("OK BUT WHAT SHOULD I DO? I HAD TO FART THOUGH");


//    }
//}


//delegate double Calculation(double a, double b);
//class Program
//{
//    static double Add(double a, double b) { return a + b; }
//    static double Subtract(double a, double b) { return a - b; }
//    static double Multiply(double a, double b) {return a * b; }
//    static double Divide(double a, double b) { return (a / b); }

//    static void Main(string[] args)
//    {
//        Calculation calculate = Add;
//        Console.WriteLine(calculate(5, 9));
//        calculate = Subtract;
//        Console.WriteLine(calculate(500, 92));
//        calculate = Multiply; 
//        Console.WriteLine(calculate(56, 65));
//        calculate = Divide;
//        Console.WriteLine(calculate(65564, 46));
//    }


//}

//using System.Net.Http.Headers;

//delegate decimal SalaryOperation(decimal salary);

//class Program
//{
//    static decimal AddBonus(decimal amount)
//    { return amount + amount * 0.1m; }

//    static decimal DeductTax(decimal amount)
//    {
//        return amount - amount * 0.05m;
//    }

//    static decimal ApplyInsurance(decimal amount)
//    {
//        return amount + 2000;
//    }

//    static void Main()
//    {
//        static void ProcessSalary(SalaryOperation operation, decimal salary)
//        {
//            Console.WriteLine(operation(salary));
//        }

//        ProcessSalary(AddBonus, 100000);
//        ProcessSalary(DeductTax, 250000);
//        ProcessSalary(ApplyInsurance, 50000);
//    }
//}

//class Program
//{
//     static int Add(int x, int y)
//    { return x + y; }

//   static int Sub(int x, int y) { return x - y; }
//    static void Main()
//    {


//        Func<int, int, int> calc = Add;

//        Console.WriteLine(calc(5, 6));

//        calc = Sub;
//        Console.WriteLine(calc(20, 8));

//    }
//}

//class Employee
//{
//    public string Name { get; set; } = "";
//    public decimal Salary { get; set; }
//}

//class Program
//{
//    static decimal AddBonus(Employee emp)
//    { return emp.Salary + (emp.Salary * 0.1m); }

//    static decimal DeductTax(Employee emp)
//    {
//        return emp.Salary - emp.Salary * 0.05m;
//    }

//    static decimal ApplyInsurance(Employee emp)
//    {
//        return emp.Salary + 2000;
//    }

//    static void Main()
//    {
//        static void Process(Employee employee, Func<Employee, decimal> calculation)
//        {
//            decimal result = calculation(employee);

//            Console.WriteLine($"{employee.Name}: {result}");
//        }

//        Employee emp1 = new Employee() { Name = "saddam", Salary = 44000 };
//        Employee emp2 = new Employee() { Name = "bahadur", Salary = 95000 };
//        Process(emp1, AddBonus);
//        Process (emp2, DeductTax);
//    }



//}


//class Program
//{
//    static void Main(string[] args)
//    {
//        Func<int, int> cube = x => x * x * x;
//        Console.WriteLine($"Cube of 4 is {cube(4)}");

//    }
//}

//Func<int, int, int> max = (a, b) =>
//{
//    if (a > b)
//        return a;

//    return b;
//};

//Console.WriteLine(max(50, 100));
//Console.WriteLine(max(85, 1000));

//class Product
//{
//    public string Name { get; set; } = "";
//    public decimal Price { get; set; }
//}
//class Program
//{
//    static void Main(string[] args)
//    {
//        Func<Product, bool> isExpensive = p => p.Price > 100;
//        Product p1 = new Product()
//        {
//            Name = "Santoor",
//            Price = 100
//        };

//        Product p2 = new Product() { Name = "Lux", Price = 130 };

//        Console.WriteLine(isExpensive(p1));
//        Console.WriteLine(isExpensive(p2));
//    }

//}
//using System.Linq;

//List<int> numbers = new()
//{
//    10,20,30,40,50,60
//};

//var result = numbers.Where(n => n > 30);
//foreach (var number in result)
//{
//    Console.WriteLine(number);
//}


//class Student
//{
//    public string Name { get; set; } = "";
//    public int Marks { get; set; }
//}
//class Program
//{
//    static void Main()
//    {
//        List<Student> list = new List<Student>()
//        {
//            new Student() { Name = "Koushik", Marks = 85 },
//            new Student() { Name = "Irteza", Marks = 99 },
//            new Student() { Name = "Ayush", Marks = 70 },
//            new Student() { Name = "Aamish", Marks = 95 },
//            new Student() { Name = "Sundar", Marks = 55 },
//        };

//        var result = list.Where(marks => marks.Marks >= 60).Select(s => s.Name);

//        foreach (var student in result)
//        {
//            Console.WriteLine(student);

//        }





//    }
//}

//class Product
//{
//    public string Name { get; set; } = "";
//    public decimal Price { get; set; }
//}

//class Program
//{
//    static void Main(string[] args)
//    {
//        List<Product> products = new List<Product>()
//        {
//            new Product() { Name = "Laptop", Price = 1200 },
//            new Product() { Name = "Mouse", Price = 25 },
//            new Product() { Name = "Keyboard", Price = 75 },
//            new Product() { Name = "Monitor", Price = 249 },
//            new Product() { Name = "Headphones", Price = 89 }
//        };


//        var result = products.Where(p => p.Price > 100).OrderByDescending(p => p.Price).Select(p => p.Name);
//        foreach (var product in result)
//        {
//            Console.WriteLine(product);
//        }
//    }
//}

//class Program
//{
//    static void Print(IEnumerable<int> nums)
//    {
//        foreach (var num in nums)
//        {
//            Console.WriteLine(num);
//        }
//    }
//    static void Main()
//    {
//        List<int> numbers = new()
//        {
//            10,20,30,40,50
//        };

//        int[] Array = [ 60, 70, 80, 90, 100 ];

//        Print(numbers);
//        Print(Array);
//    }



//    }

//class Program
//{
//    static void Main()
//    {
//        List<string> names = new()
//        {
//    "Ali",
//    "Sara",
//    "John",
//    "Ahmed"
//        };
//        var result = names.Where(n => n.StartsWith("A"));
//        Console.WriteLine("Before foreach");
//        names.Add("Ansari");
//        foreach (var name in result)
//        {
//            Console.WriteLine(name);
//        }

//    }
//}

//class Product
//{
//    public string Name { get; set; } = "";
//    public decimal Price { get; set; }
//}


//class Program
//{
//    static void Main()
//    {
//        List<Product> products = new List<Product>()
//        {
//            new Product() { Name = "Laptop", Price = 1200 },
//            new Product() { Name = "Mouse", Price = 25 },
//            new Product() { Name = "Keyboard", Price = 75 },
//            new Product() { Name = "Monitor", Price = 249 },
//            new Product() { Name = "Headphones", Price = 89 }
//        };

//        IEnumerable<Product> expensive =
//            products.Where(p => p.Price > 100);

//        foreach (var product in expensive)
//        {
//            Console.WriteLine(product.Name);
//        }

//        Console.WriteLine("Adding a new product...");

//        products.Add(new Product() { Name = "Smartphone", Price = 800 });
//        foreach(var product in expensive)
//        {
//            Console.WriteLine(product.Name);
//        }
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Stack<int> numbers = new Stack<int>();
//        numbers.Push(10);
//        numbers.Push(20);
//        numbers.Push(30);
//        Console.WriteLine(numbers.Pop());
//        Console.WriteLine(numbers.Peek());

//    }
//}


//namespace School
//{
//    class Student
//    {
//    }

//    class Program
//    {
//        static void Main()
//        {
//            Student student = new Student();
//        }

//    }
//}

//namespace Company.HR
//{ 
//    class Employee
//    {
//        public string Name { get; set; } = "";
//        public int Id { get; set; }
//    }
//}



//namespace Company.Sales
//{
//    class Employee
//    {
//        public string Name { get; set; } = "";
//        public int Id { get; set; }
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Company.HR.Employee hrEmployee = new Company.HR.Employee() { Name = "Alice", Id = 1 };
//        Company.Sales.Employee salesEmployee = new Company.Sales.Employee() { Name = "Bob", Id = 2 };
//        Console.WriteLine($"HR Employee: {hrEmployee.Name}, ID: {hrEmployee.Id}");
//        Console.WriteLine($"Sales Employee: {salesEmployee.Name}, ID: {salesEmployee.Id}");
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Student student1 = new Student("Ali", 85);
//        Student student2 = new Student("Ali", 85);

//        Console.WriteLine(student1 == student2);


//    }
//    public record Student(string Name, int Marks);

//}

//public record Car(
//    string Brand,
//    int Year
//);
//class Program
//{
//    static void Main()
//    {
//        Car car1 = new Car("Toyota", 2020);

//        Car car2 = car1 with { Year = 2021 };

//        Console.WriteLine($"Car 1: {car1.Brand}, Year: {car1.Year}");
//        Console.WriteLine($"Car 2: {car2.Brand}, Year: {car2.Year}");
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Stack<int> numbers = new Stack<int>();
//        numbers.Push(10);
//        numbers.Push(20);
//        numbers.Push(30);
//        numbers.Pop();
//        foreach (var number in numbers)
//        {
//            Console.WriteLine(number);
//        }


//    }
//}


//class Program
//{
//    static void Main()
//    {
//        Stack<string> technology = new Stack<string>();
//        technology.Push("Chrome");
//        technology.Push("Youtube");
//        technology.Push("Github");

//        while (technology.Count > 0)
//        {
//            Console.WriteLine($"Current top item: {technology.Peek()}");
//            technology.Pop();
//        }
//    }
//}

//class Program
//{
//    static void Main()
//    {

//        Console.WriteLine("Enter a string to reverse:");
//        string input = Convert.ToString(Console.ReadLine());
//        string result = ReverseString(input);
//        Console.WriteLine(result);
//        static string ReverseString(string text)
//        {
//            Stack<char> charStack = new Stack<char>();



//            foreach (char c in text)
//            {
//                charStack.Push(c);
//            }
//            // Stack<string> reversed = new Stack<string>(); 

//            //while (charStack.Count > 0)
//            //{
//            //    reversed.Push(charStack.Pop().ToString());

//            //}

//            string result = string.Join("", charStack);


//            return result;

//        }


//    }
//}

//class Program
//{
//    static void Main()
//    {
//        var AnOb = new { Name = "Ali", Age = 25, Country = "India" };
//        Console.WriteLine($"Name: {AnOb.Name}, Age: {AnOb.Age}, Country: {AnOb.Country}");
//    }
//}



