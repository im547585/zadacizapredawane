namespace Ex1._13102026
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<double> not0 = new();
            List<double> not01 = new();
            Console.WriteLine("Въведете числа; за край 0.");
            double[] numbers = Console.ReadLine().Split().Select(double.Parse).ToArray();
            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] >= 0)
                {
                    not01.Add(numbers[i]);
                    

                }

                if (numbers[i] < 0)
                {
                    not0.Add(numbers[i]);
                    

                }
            }
            Console.WriteLine("+: ");
            Console.Write(string.Join("", not01.Count));
            Console.WriteLine("-: ");
            Console.WriteLine(string.Join("", not0.Count));
        }
    }
}
