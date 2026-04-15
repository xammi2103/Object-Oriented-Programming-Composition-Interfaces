using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Composition_interfaces_1___25._04._25
{
    internal class Person
    {
        string name;
        string surname;

        public string Name { get; set; }
        public string Surname { get; set; }

        public Person(string name, string surname) 
        { 
            Name = name;
            Surname = surname;
        }
    }
}
