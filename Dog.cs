using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mssa_class_animal.Models
{   
    internal class Dog
    {
        private string breed;
        private int age;
        private string name;
        private double weight;
        private string color;

        public string Breed
        {
            get { return breed; }
            set { breed = value; }
        }

        public int Age
        {
            get { return age; }
            set { age = value; }
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public double Weight
        {
            get { return weight; }
            set { weight = value; }
        }

        public string Color
        {
            get { return color; }
            set { color = value; }
        }
    }
}
