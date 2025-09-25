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
    public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.ToTable("Customer");
            builder.HasData
                (
                new Customer
                {
                    Id = 1,
                    FName = "DrRehab",
                    LName = "Mohammed",
                    Age = 30,
                    address= "Cairo"
                });

              
        }
    }
}
