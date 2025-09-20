using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Models
{
    internal class Student
    {

        public int Id { get; set; }

        public string Name { get; set; } = null!; 

        public int Age { get; set; }

        [InverseProperty(nameof(Course.Students))]
        public ICollection<Course> Courses { get; set; } = new HashSet<Course>();



        public ICollection<CourseStuent> Studentcourse { get; set; } = new HashSet<CourseStuent>();







    }
}
