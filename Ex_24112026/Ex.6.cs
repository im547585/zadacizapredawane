using System;
using System.Collections.Generic;
using System.Text;

namespace Ex_24112026
{
    internal class Ex6
    {
        static void Main(string[] args)
        {
            Console.Write("Въведете начало на интервала: ");
            int a = int.Parse(Console.ReadLine());

            Console.Write("Въведете край на интервала: ");
            int b = int.Parse(Console.ReadLine());

            int count = 0;

            for (int i = a; i <= b - 2; i += 2)
            {
                bool prime1 = true;
                bool prime2 = true;

                if (i < 2)
                {
                    prime1 = false;
                }

                if (i + 2 < 2)
                {
                    prime2 = false;
                }

                for (int j = 2; j * j <= i; j++)
                {
                    if (i % j == 0)
                    {
                        prime1 = false;
                        break;
                    }
                }

                for (int j = 2; j * j <= i + 2; j++)
                {
                    if ((i + 2) % j == 0)
                    {
                        prime2 = false;
                        break;
                    }
                }

                if (prime1 && prime2)
                {
                    Console.WriteLine("({0}, {1})", i, i + 2);
                    count++;
                }
            }

            Console.WriteLine("Общ брой двойки близнаци: {0}", count);
        }
    }
}
