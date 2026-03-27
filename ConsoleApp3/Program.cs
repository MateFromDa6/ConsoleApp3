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
            Console.WriteLine(legidosebb);
            legidosebb.AgeUp(10);
            Console.WriteLine(legidosebb);
            Console.WriteLine("-----------------------------------");
            var korszerint = dinos.OrderBy(d => d.age);
            foreach (Dino d in korszerint)
            {
                Console.WriteLine(d);
            }

            Console.WriteLine("-----------------------------------");
            var abcsorrend = dinos.OrderBy(d => d.name);
            foreach (Dino d in abcsorrend)
                Console.WriteLine(d);
            Console.WriteLine("-----------------------------------");
            Dino legnahazebb = dinos.First();
            foreach (Dino d in dinos)
            {
                if (d.weight > legnahazebb.weight)
                {
                    legnahazebb = d;
                }
            }
            Console.WriteLine(legnahazebb);
            Console.WriteLine("-----------------------------------");
            var dinoTipusT = dinos.Select(d => d.type).Distinct().ToList();

            //foreach (var item in dinoTipusT)
            //{
            //        Console.WriteLine(item);
            //}


            foreach (string item in dinoTipusT)
            {
                item.Replace(" ", "");
                if (item.StartsWith("T"))
                    Console.WriteLine(item);
            }
            Console.WriteLine("-----------------------------------");
            var dinoNevT = dinos.Select(d => d.name).ToList();
            foreach (var item in dinoNevT)
            {
                if (item.StartsWith("T"))
                    Console.WriteLine(item);
            }
            Console.WriteLine("-----------------------------------");
            var dinoSulyNagyobb = dinos.OrderByDescending(d => d.weight).ToList();
            for (int i = 0; i < dinoSulyNagyobb.Count; i++)
            {
                if (dinoSulyNagyobb[i] == dinoSulyNagyobb[i + 1])
                {
                    Console.WriteLine(dinoSulyNagyobb[i]);
                }
                else
                {
                    Console.WriteLine(dinoSulyNagyobb[i]);
                    break;
                }
            }
            Console.WriteLine("-----------------------------------");
            foreach (Dino d in dinos)
            {
                if (d.name.Contains("s"))
                    Console.WriteLine(d);
            }
            Console.WriteLine("-----------------------------------");
            foreach (Dino d in dinos)
            {
                if (d.name.Contains("s") && d.age > 100)
                    Console.WriteLine(d);
            }
            Console.WriteLine("-----------------------------------");
            foreach (Dino d in dinos)
            {
                if (d.adopted == false)
                    Console.WriteLine(d);
            }
            Console.WriteLine("-----------------------------------");

            foreach (Dino d in dinos)
            {
                if (d.adopted == false || d.weight > 1000)
                {
                    Console.WriteLine(d);
                    d.Adopt();
                    Console.WriteLine("--Adopt--");
                    Console.WriteLine(d);
                }
            }

            Console.WriteLine("-----------------------------------");
            foreach (Dino d in dinos)
            {
                if (d.name.Length > 3)
                {
                    Console.WriteLine(d);
                    d.Reaname("csak egy dino");
                    Console.WriteLine("--Rename--");
                    Console.WriteLine(d);
                }
            }
            Console.WriteLine("-----------------------------------");
            foreach (Dino d in dinos)
            {
                if (d.name.Length > 3)
                {
                    d.AgeUp(77);
                    Console.WriteLine(d);
                }
            }
            Console.WriteLine("-----------------------------------");
            foreach (Dino d in dinos)
            {
                if (d.name.Length > 3)
                {
                    d.EditWeight(777);
                    Console.WriteLine(d);
                }
            }

        }

    }
}
