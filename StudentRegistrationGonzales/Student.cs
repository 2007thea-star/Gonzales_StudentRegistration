using System;

namespace StudentRegistrationGonzales
{
    public class Student
    {
        public int StudentId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleInitial { get; set; }
        public string Birthdate { get; set; }
        public string Gender { get; set; }
        public string Address { get; set; }
        public string Course { get; set; }
        public string Year { get; set; }
        public byte[] ImageData { get; set; }
    }
}