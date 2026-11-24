namespace XA_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Въведете, числа (цели) с интервал");
            Console.Write("ЧИСЛА: ");
            int[] numbers = Console.ReadLine().Split().Select(int.Parse).ToArray();
            int temp = 0;

            for (int write = 0; write < numbers.Length; write++)
            {
                for (int sort = 0; sort < numbers.Length - 1; sort++)
                {
                    if (numbers[sort] > numbers[sort + 1])
                    {
                        temp = numbers[sort + 1];
                        numbers[sort + 1] = numbers[sort];
                        numbers[sort] = temp;
                    }
                }
                Console.Write("{0} ", numbers[write]);
            }
        }
    }
}
