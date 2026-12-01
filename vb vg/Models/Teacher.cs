using System;

namespace SchoolerStudents.Models
{
    public class Teacher : User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Patronimyc { get; set; }
        List<string> AcademicList {  get; set; }
        
        public Teacher(
            string login,
            string password,
            int new_id,
            string name, 
            string surname, 
            string patronimyc, 
            List<string> academicList
            ) : base(login, password, isTeacher: true)
        {
            Id = new_id;
            Name = name;
            Surname = surname;
            Patronimyc = patronimyc;
            AcademicList = academicList;
        }
    }
}
