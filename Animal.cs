using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mssa_class_animal
{
    public class Animal
    {
        // member variables (attributes)
        private string type;
        private double weight;
        private string color;

        // properties
        public string Type
        {
            get { return type; }
            set { type = value; }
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
