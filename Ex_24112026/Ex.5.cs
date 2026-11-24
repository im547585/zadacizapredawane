using System;
using System.Collections.Generic;
using System.Text;

namespace Ex_24112026
{
    internal class Ex5
    {
        //static void Main(string[] args)
        //{
        //    Console.Write("Въведете цяло число [0..255]: ");
        //    int number = int.Parse(Console.ReadLine());

        //    if (number < 0 || number > 255)
        //    {
        //        Console.WriteLine("Невалидно число!");
        //        return;
        //    }

        //    string binary = "";

        //    while (number > 0)
        //    {
        //        binary = (number % 2) + binary;
        //        number = number / 2;
        //    }

        //    while (binary.Length < 8)
        //    {
        //        binary = "0" + binary;
        //    }

        //    Console.WriteLine("Двоичен запис: " + binary);

        //    bool valid = true;
        //    bool zeroFound = false;

        //    for (int i = 0; i < binary.Length; i++)
        //    {
        //        if (binary[i] == '0')
        //        {
        //            zeroFound = true;
        //        }
        //        else if (binary[i] == '1' && zeroFound == true)
        //        {
        //            valid = false;
        //            break;
        //        }
        //    }

        //    if (valid)
        //    {
        //        Console.WriteLine("Валиден октет за маска");
        //    }
        //    else
        //    {
        //        Console.WriteLine("Невалиден октет за маска");
        //    }
        //}
    }
}
