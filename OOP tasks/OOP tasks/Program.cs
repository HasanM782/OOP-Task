
using OOP_tasks;
//class program
//{
//    static void Main(string[] args)
//    {
//        Doctor[] getAllinfo = new Doctor[3]
//        {
//            new Doctor { FullName = "Dr. John Smith", Age = 45, Email = "johnsmith@exanmple",Adress ="street1" },
//            new Doctor { FullName = "Dr. Emily Johnson", Age = 38, Email = "emjohnson@example",Adress = "street2"},
//            new Doctor { FullName = "Dr. Michael Brown", Age = 50, Email = "michaelbrown@example", Adress = "street3" }
//        };
//        // Display all doctors' information
//        foreach (var doctor in getAllinfo)
//        {
//            Console.WriteLine(doctor.GetAll());
//        }
//        Console.WriteLine("\n=== SearchByfullName ===");
//        Console.WriteLine("Please enter the Full Name");
//        string searchName = Console.ReadLine();
//        bool found = false;
//        foreach (var doctor in getAllinfo)
//        {
//            if (doctor.GetFullName().Equals(searchName, StringComparison.OrdinalIgnoreCase))// ordinal ignore case  boyuk kicik herf ferqini yox sayir
//            {
//                Console.WriteLine("Doctor found:");

//                found = true;
//                break;
//            }
//            if (!found)
//            {
//                Console.WriteLine("Doctor not found.");
//            }


//        }
//        Console.WriteLine("\n === SortByAge ===");
//        Array.Sort(getAllinfo, (d1, d2) => d1.SortByAge().CompareTo(d2.SortByAge()));
//        foreach (var doctor in getAllinfo)
//        {
//            Console.WriteLine($"{doctor.FullName}-{doctor.Age}");
//        }

//        Console.WriteLine("\n=== GetAverageAge ===");
//         int totalAge = 0;
//        foreach (var doctor in getAllinfo)
//            {
//            totalAge += doctor.Age;
//        }
//        int averageAge = getAllinfo[0].GetAverageAge(totalAge, getAllinfo.Length);
//        Console.WriteLine($"Average Age of Doctors: {averageAge}");

//    }


//}    
//using System;

//namespace OOP_tasks
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            Console.WriteLine("=== Create New User ===");

//            try
//            {
//                Console.Write("Enter username: ");
//                string username = Console.ReadLine();

//                Console.Write("Enter password: ");
//                string password = Console.ReadLine();

//                Console.Write("Enter age (optional): ");
//                string ageInput = Console.ReadLine();

//                int age = 0;
//                if (!string.IsNullOrWhiteSpace(ageInput))
//                    age = int.Parse(ageInput); // sadəcə çevirmə

//                // User obyektini yarat — əgər səhv varsa, User atacaq
//                User user = new User(username, password, age);

//                Console.WriteLine("\nUser created successfully!");
//                Console.WriteLine($"Username: {user.Username}");
//                Console.WriteLine($"Age: {user.Age}");
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"\nError: {ex.Message}");
//            }

//            Console.WriteLine("\nPress Enter to exit...");
//            Console.ReadLine();
//        }
//    }
//}

using System;

namespace OOP_tasks
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Simple Calculator ===");

            Console.Write("Enter first number: ");
            string input1 = Console.ReadLine();

            Console.Write("Enter second number: ");
            string input2 = Console.ReadLine();

            Console.Write("Enter operation (+, -, *, /): ");
            string operation = Console.ReadLine();

         
            if (input1 == "" || input2 == "")
            {
                Console.WriteLine("Error: You must enter both numbers!");
                return;
            }

            
            bool firstIsNumber = true;
            bool secondIsNumber = true;

           
            foreach (char c in input1)
            {
                if (!(char.IsDigit(c) || c == '.'))
                {
                    firstIsNumber = false;
                    break;
                }
            }

            foreach (char c in input2)
            {
                if (!(char.IsDigit(c) || c == '.'))
                {
                    secondIsNumber = false;
                    break;
                }
            }

            if (!firstIsNumber || !secondIsNumber)
            {
                Console.WriteLine("Error: Only numbers are allowed!");
                return;
            }

            
            double num1 = Convert.ToDouble(input1);
            double num2 = Convert.ToDouble(input2);

           
            if (operation != "+" && operation != "-" && operation != "*" && operation != "/")
            {
                Console.WriteLine("Error: Invalid operation! Use +, -, * or /");
                return;
            }

            
            Calculation calc = new Calculation();
            double result = calc.Calculator(num1, num2, operation);

            Console.WriteLine($"Result: {num1} {operation} {num2} = {result}");

            Console.WriteLine("\nPress Enter to exit...");
            Console.ReadLine();
        }
    }
}
