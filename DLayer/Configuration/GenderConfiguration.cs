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
    class GenderConfiguration:IEntityTypeConfiguration<Gender>
    {

        public void Configure(EntityTypeBuilder<Gender> builder)
        {
           builder.ToTable("Gender");

            builder.HasData
            (
            new Gender
            {
               Id = 1,
               NameAr="ذكر",
               NameEn="Male"       
            },
            new Gender
            {
                Id = 2,
                NameAr = "انثي",
                NameEn = "female",


            }






            );
           
        }
    }
}
