using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KatilimGiris
{
    internal class Person
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }
        public string PhoneNumber { get; set; }

        public string FullName => $"{FirstName} {LastName}";
        public string Introduce => $"Hi. I'm {FirstName}";
        public string Number => $"My Phone Number : +90 {PhoneNumber}";


    }
}
