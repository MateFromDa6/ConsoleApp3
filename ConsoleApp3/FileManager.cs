using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    public class FileManager
    {
        public static List<Dino> ReadFile(string fileName)
        {
            List<Dino> dinos = new List<Dino>();
            try
            {
                foreach (string line in File.ReadAllLines(fileName, Encoding.UTF8).Skip(1)) 
                {
                    dinos.Add(new Dino(line.Split(";")));
                }
            }
            catch (Exception e)
            {

                Console.WriteLine(e.Message);
            }
            return dinos;
        }
    }
}
