using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Models
{
    internal class Department
    {

        public int DeptId { get; set; }

        public string Deptname { get; set; }


        public DateOnly DateOfcreation { get; set; }

        public int Serial { get; set; }


       //  public int EmpolyeeId { get; set; } 
      //  public int ManageId { get; set; } 

      
         public int Managefk { get; set; }

        [InverseProperty(nameof(Empolyee.managedepartment))]
        public Empolyee? Manager { get; set; }

        [InverseProperty(nameof(Empolyee.empoloyeedepartment))]
        public ICollection<Empolyee> Empolyees { get; set; } = new HashSet<Empolyee>(); 


    }
}
