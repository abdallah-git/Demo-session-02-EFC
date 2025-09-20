using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Models
{

    [PrimaryKey(nameof(CrsId),nameof(StdId))]
    internal class CourseStuent
    {

        [ForeignKey(nameof(Student))]
        public int StdId { get; set; }


        [ForeignKey(nameof(Course))]
        public int CrsId {get; set ; }


        public int Grade { get; set; } 


        public Student Student { get; set; }
        
        public Course Course { get; set; } 
            


    }
}
