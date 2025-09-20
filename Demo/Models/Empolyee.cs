using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Models
{
    internal class Empolyee
    {




     
        public int EmpID { get; set; }


      
        public string? Empname { get; set; }

        public decimal Salary { get; set; }

     
        public int Age { get; set; }

    
        public string phonenumber { get; set; }


    
        public string password { get; set; }

       
        public string email { get; set; }


        [InverseProperty(nameof(Department.Manager))]


        public Department managedepartment { get; set; } 


        public Address empadd { get; set; }


        [ForeignKey(nameof(empoloyeedepartment))]
        public int foreignkey { get; set; }

        [InverseProperty(nameof(Department.Empolyees))]
        public Department empoloyeedepartment { get; set; } = null!; 








    }
}
