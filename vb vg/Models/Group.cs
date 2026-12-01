using System;
using System.Collections.Generic;
using System.Text;

namespace vb_vg.Models
{
    public class Group
    {
        public string Title { get; set; }
        public string Facoulty { get; set; }
        public DateTime DateOfStart { get; set; }
        public int Course {  get; set; }

        public Group(string new_title, string new_facoulty, DateTime date)
        {
            Title = new_title;
            Facoulty = new_facoulty;
            DateOfStart = date;
            Course = DateTime.Now.Year - date.Year;
        }
    }
}
