//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace OOP_tasks
//{
//    internal class User
//    {
//        public string Username {  get; set; }
//        public string Password { get; set; }
//        public int Age { get; set; }

//        public User (string username,string password ,int age = 0)
//        {
//            if (string.IsNullOrWhiteSpace(username))
//            {
//                throw new ArgumentException("Username cannot be null or empty.", nameof(username));
//            }
//            if (string.IsNullOrWhiteSpace(password))
//            {
//                throw new ArgumentException("Password cannot be null or empty.", nameof(password));
//            }

//            if (password.Length < 8)
//            {
//                throw new ArgumentException("Password must be at least 8 characters long.", nameof(password));
//            }
//           if (! password.Any(char.IsUpper))
//                throw new ArgumentException("Password must contain at least one uppercase letter.", nameof(password));
//              if (! password.Any(char.IsDigit))
//                throw new ArgumentException("Password must contain at least one digit.", nameof(password));

//            {
//                throw new ArgumentException("Password must contain at least one uppercase letter, one lowercase letter, and one digit.", nameof(password));
//            }
//            if (age < 0)
//            {
//                throw new ArgumentOutOfRangeException(nameof(age), "Age cannot be negative.");
//            }

//            Username = username;
//            Password = password;
//            Age = age;

//        }       
//     }
//}
