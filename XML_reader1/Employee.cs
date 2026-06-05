using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
namespace XML_reader1
{
    public class Employee
    {
        public string Name { get; private set; }
        public int Age { get; private set; }
        public bool Programmer { get; private set; }

        public Employee(string name, int age, bool programmer)
        {
            Name = name;
            Age = age;
            Programmer = programmer;
        }

        public override string ToString()
        {
            return Name;
        }
    }

}
