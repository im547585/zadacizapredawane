
using System;
using System.Collections.Generic;

namespace Exam_Ex._6._28112026
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> players = new List<int>();

            Console.WriteLine("How many players you want to add?");
            int numberOfPlayers = int.Parse(Console.ReadLine());

            for (int i = 0; i < numberOfPlayers; i++)
            {
                Console.Write($"Enter the points of player {i + 1}:");
                players.Add(int.Parse(Console.ReadLine()));
            }

            Console.WriteLine("A) All player's points:");

            for (int i = 0; i < players.Count; i++)
            {
                Console.WriteLine($"Player {i + 1}: {players[i]} points.");
            }


            Console.WriteLine($"B) The best result is: {players.Max()} points, player {players.IndexOf(players.Max()) + 1}.");

            Console.WriteLine("C) Average result: {0:F2}", (double)players.Sum() / players.Count);

            Console.Write("D) Number of players who threw above 10 meters:");

            int count = 0;

            for (int i = 0; i < players.Count; i++)
            {
                if (players[i] > 10)
                {
                    count++;
                }
            }

            Console.WriteLine(count);
            players.Reverse();
            Console.Write("E)Results in vazh: ");
            Console.Write(string.Join(", ", players));


        }
    }
}
