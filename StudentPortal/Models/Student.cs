using System;
using System.ComponentModel.DataAnnotations;

namespace StudentPortal.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required]
        public string FullName { get; set; }

        public string FatherName { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }

        public string CNIC { get; set; }

        public DateTime DateOfBirth { get; set; }

        public string Gender { get; set; }

        public string DegreeProgram { get; set; }

        public int Semester { get; set; }
    }
}
