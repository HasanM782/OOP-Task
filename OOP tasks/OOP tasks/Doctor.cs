//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace OOP_tasks
//{
//    public class Doctor
//    {
//        public string FullName { get; set; }
//        public int Age { get; set; }
//        public string Email { get; set; }
//        public string Adress { get; set; }

//        public Doctor() { }
        
//        public Doctor(string fullName, int age, string email, string adress)
//        {
//            FullName = fullName;
//            Age = age;
//            Email = email;
//            Adress = adress;
//        }


//        //getall  methodu asagidaki gibidir
//        public string GetAll()
//        {
//            return $"Doctor's Name: {FullName}, Age: {Age}, Email: {Email}, Adress: {Adress}";
//        }
//        public string GetFullName()
//        {
//            return FullName;
//        }
//        public int SortByAge()
//        {
//            return Age;
//        }
//        public int GetAverageAge(int totalAge, int numberOfDoctors)
//        {
//            return totalAge / numberOfDoctors;
//        }
//    }
//}
