
using Demo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Configrutions
{
    internal class Departmentconfigrutions : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> d)
        {
            d.ToTable("Departments", "Sales");


            
                d.HasKey(d => d.DeptId);
                //D.Property(D => D.DeptId).ValueGeneratedNever();
                d.Property(D => D.DeptId)
                .UseIdentityColumn(10, 10);


                d.Property(D => D.Deptname)
                        .HasColumnName("DepartmentName")
                        .HasColumnType("varchar")
                        .HasMaxLength(20)
                        .IsRequired(false)
                        .HasDefaultValue("HR");

                d.Property(D => D.DateOfcreation)
                         .HasAnnotation("DateType", "Date")
                         //.HasDefaultValue(DateOnly.FromDateTime(DateTime.Now));
                         .HasDefaultValueSql("GetDate()");
                //.HasComputedColumnSql


                d.Ignore(d => d.Serial);
            }
        }
    }

