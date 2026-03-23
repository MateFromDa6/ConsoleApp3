using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    public class Dino
    {
        public string name { get; set; }
        public string color { get; set; }
        public double weight { get; set; }
        public int age { get; set; }
        public string type { get; set; }
        public bool adopted { get; set; }

        public Dino(string[] data)
        {
            this.name = data[0];
            this.color = data[1];
            this.weight = double.Parse(data[2]);
            this.age = int.Parse(data[3]);
            this.type = data[4];
            this.adopted = bool.Parse(data[5]);
        }

        public override string ToString()
        {
            return $"{name}--{color}--{weight}--{age}--{type}--{adopted}";
        }

        public void Adopt()
        {
            if (adopted == false)
            {
                adopted = true;
            }
            else 
            {
                adopted = true;
            }
        }

        public double EditWeight(double newWeight)
        {
            weight = newWeight;
            return weight;
        }

        public int AgeUp(int newAge)
        {
            age += newAge;
            return age;
        }

        public string Reaname(string newName)
        {
            if (adopted == true) 
            {
            name = newName;
            return name;
            }
            else
            {
                return name;
            }

        }


    }
}