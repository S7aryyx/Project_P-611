using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace SchoolerStudents.Models
{
    public class Students : User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Patronimyc { get; set; }
        public double Avg_grade { get; set; }
        public int Age { get; set; }
        public Group Group { get; set; }
        public List<int> Grades { get; set; }
        public DateTime DateOfBirth { get; set; }
        public bool isMale { get; set; }

        public Students(string login, string password,Group group, string name, string surname, string patronimyc, DateTime dob, bool isMale) 
                : base(login, password, isTeacher: false)
        {
            Group = group;
            Name = name;
            Surname = surname;
            Patronimyc = patronimyc;
            DateOfBirth = dob;
            this.isMale = isMale;
            Age = DateTime.Now.Year - dob.Year;
            Grades = new List<int>();
            Avg_grade = 0.0;
        }
    }
}


//Перерывчик
