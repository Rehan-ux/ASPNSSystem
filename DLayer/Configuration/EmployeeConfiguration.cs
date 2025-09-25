using DLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DLayer.Configuration
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            ////
            //builder.HasOne(E => E.Department)
            //    .WithMany()
            //    .HasForeignKey(E => E.Department);
            ////
            builder.ToTable("Employee");
            
            builder.HasData
                (
                new Employee
                {
                    Id = 1,
                    NameAr = "أحمد",
                    NameEn = "Ahmed",
                    DateOfBirth = 10 / 23 / 2000,
                    phoneNumber = 0112986754,
                    Address = "Cairo",
                    Email = "Ahmed@gmail.come",
                    DepartmentId=1
                });
                
        }
    }
}
