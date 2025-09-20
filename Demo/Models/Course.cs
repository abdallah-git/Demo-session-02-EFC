using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Models
{
    internal class Course
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;


        [InverseProperty(nameof(Student.Courses))]
        public ICollection<Student> Students { get; set; } = new HashSet<Student>();



        public ICollection<CourseStuent> CourseStuents { get; set; } = new HashSet<CourseStuent>();











    }
}
