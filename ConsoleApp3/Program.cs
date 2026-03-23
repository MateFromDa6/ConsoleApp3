namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Dino> dinos = FileManager.ReadFile("dino.csv");
            foreach (Dino d in dinos)
            {
                Console.WriteLine(d);

            }
            Console.WriteLine("-----------------------------------");
            Console.WriteLine(dinos.Count);
            Console.WriteLine("-----------------------------------");
            Dino legidosebb = dinos.First();
            foreach (Dino d in dinos)
            {
                if (d.age > legidosebb.age)
                {
                    legidosebb = d;
                }
            }
            Console.WriteLine( legidosebb);
            legidosebb.AgeUp(10);
            Console.WriteLine(legidosebb);
            Console.WriteLine("-----------------------------------");
            var korszerint = dinos.OrderBy(d => d.age);
            foreach (Dino d in korszerint)
            {
                Console.WriteLine(d);
            }
            Console.WriteLine("-----------------------------------");
            Console.WriteLine("-----------------------------------");
            Console.WriteLine("-----------------------------------");
            Console.WriteLine("-----------------------------------");
            Console.WriteLine("-----------------------------------");
        }
    }
}
