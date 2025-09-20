
using Demo.Configrutions;
using Demo.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Demo
{
    internal class CompanyG01DbContext:DbContext
    {

        public CompanyG01DbContext():base()
        {
            
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server =.;Database = CompanyG01Db;Trusted_Connection = True;TrustServerCertificate = true"); 
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {


            //modelBuilder.ApplyConfiguration<Department>(new Departmentconfigrutions());
            //modelBuilder.ApplyConfiguration<Empolyee>(new Empolyeeconfigure()); 

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            modelBuilder.Entity<Empolyee>()
                        .HasOne(e => e.managedepartment)
                        .WithOne(b => b.Manager)
                        .HasForeignKey<Department>(e => e.Managefk)
                        .IsRequired(true)
                        .OnDelete(DeleteBehavior.SetNull);

            //modelBuilder.Entity<Empolyee>()
            //    .HasOne<Department>()
            //    .WithOne(); 

            //modelBuilder.Entity<Department>()
            //           .HasOne(e => e.Manager)
            //           .WithOne(b => b.managedepartment)
            //           .HasForeignKey<Department>(e => e.Managefk)
            //           .IsRequired(true)
            //           .OnDelete(DeleteBehavior.SetNull);


            //modelBuilder.Entity<Empolyee>()
            //    .HasOne(b => b.empoloyeedepartment)
            //    .WithMany(b => b.Empolyees)
            //    .HasForeignKey(d => d.foreignkey);




            

            modelBuilder.Entity<Student>()
                .HasMany(e => e.Studentcourse)
                .WithOne(e => e.Student)
                .HasForeignKey(e => e.StdId)
                .OnDelete(DeleteBehavior.SetNull); 
               






        }




        public DbSet<Empolyee> Empolyees { get; set; }

        // public DbSet<Department> Departments { get; set; }

        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }









    }
}
