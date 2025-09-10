using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Taboada_InheritanceUserInput
{
    class Shoe //Base class (Parent)
    {
        //fields
        public string brand;
        public string name;

        //properties
        public string Brand
        {
            get { return brand; }
            set { brand = value; }
        }

        public string Name 
        {
            get { return name; }
            set { name = value; }
        }

        //Method to display Shoe info
        public void DisplayShoeInfo()
        {
            Console.WriteLine($"Shoe brand is: {Brand}");
            Console.WriteLine($"Shoe name is: {Name}");
        }
    }

    class FomalShoe : Shoe //Derived class (child)
    {
        public string 
    }
}
