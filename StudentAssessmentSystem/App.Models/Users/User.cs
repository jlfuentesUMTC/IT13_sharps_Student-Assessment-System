namespace App.Models.Users
{
    using System;
    public abstract class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string FullName { get; set; }
        public bool IsActive { get; set; }
        public DateTime? LastLogin { get; set; }

         // "Admin", "Teacher" or "Student" (the UI maps this to its own role enum)
         public abstract string RoleName { get; }
     }

     public class Admin : User
     {
         public override string RoleName { get { return "Admin"; } }
     }

     public class Teacher : User
     {
         public override string RoleName { get { return "Teacher"; } }
     }

     public class Student : User
     {
         public override string RoleName { get { return "Student"; } }
     }
}
