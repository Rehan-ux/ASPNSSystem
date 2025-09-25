using Org.BouncyCastle.Bcpg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DLayer.Entities
{
    public class Customer :BaseDomain
    {
       // public static bool Add { get; set; }
        public string FName { get; set; }  
        public string LName {  get; set; }
        public int Age { get; set; }
        public string address { get; set; } 
    }
}
