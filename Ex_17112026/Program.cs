using System.Collections;
using System.ComponentModel.Design;

namespace Ex_17112026
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Menu();
        }
        static public void NewList()
        {
            ArrayList list1 = new ArrayList();
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.BackgroundColor = ConsoleColor.White;
            Console.WriteLine("Създаден е нов списък с покупки.");
            Console.ResetColor();
            Menu();
        }
        static public void AddProduct(ArrayList list1)
        {
            Console.Clear();
            Console.WriteLine("Колко прдоукта искате да добавите?");
            int count = int.Parse(Console.ReadLine());
            for (int i = 0; i < count; i++)
            {
                Console.Write("Въведете името на продукта: ");
                string product = Console.ReadLine();
                list1.Add(product);
                Console.Write("Въведете количеството: ");
                int quantity = int.Parse(Console.ReadLine());
                list1.Add(quantity);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.BackgroundColor = ConsoleColor.White;
                Console.WriteLine($"Продуктът {product} е добавен към списъка.");
                Console.ResetColor();
            }
            Menu();
        }
        static void ShowList(ArrayList list1)
        {
            Console.Clear();
            Console.WriteLine("Списъкът с покупки:");
            for (int i = 0; i < list1.Count; i += 2)
            {
                string product = (string)list1[i];
                int quantity = (int)list1[i + 1];
                Console.WriteLine($"Продукт: {product}, Количество: {quantity}");
            }
            Menu();
        }

        static public void Menu()
        {
            Console.WriteLine("Изберете опция:");
            Console.WriteLine("1. Създайте нов списък с покупки\n2. Добавете продукт към списъка\n3. Покажете списъка\n4. Излез");
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.BackgroundColor = ConsoleColor.White;
            Console.Write("ИЗБОР: (пр. 0): ");
            Console.ResetColor();
            int choice = int.Parse(Console.ReadLine());
            if (choice == 1)
            {
                NewList();
            }
            else if (choice == 2)
            {
                Console.Clear();
                AddProduct(new ArrayList());
            }
            else if (choice == 3)
            {
                ShowList(new ArrayList());
            }
            else if (choice == 4)
            {
                return;
            }
            else
            {
                return;
            }
        }
    }
}
