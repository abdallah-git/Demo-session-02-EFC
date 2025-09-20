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
    internal class Empolyeeconfigure : IEntityTypeConfiguration<Empolyee>
    {
        public void Configure(EntityTypeBuilder<Empolyee> d)
        {
            d.HasKey(b => b.EmpID);
            //modelBuilder.Entity<Empolyee>().Property<string>("name");
            //modelBuilder.Entity<Empolyee>().Property("Empname");


            d.Property(b => b.Empname)
                                           .HasColumnName("empolyeename")
                                           .HasColumnType("varchar")
                                           .HasMaxLength(50)
                                           .IsRequired(false);

        }
    }
}