using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Ex._2._20102026
{
    internal class Darts
    {
		private int id;

		public int ID
		{
			get { return id; }
			set { id = value; }
		}

		private string name;

		public string Name
		{
			get { return name; }
			set { name = value; }
		}

		private string surname;

		public string Surname
		{
			get { return surname; }
			set { surname = value; }
		}

		private double bet;

		public double Bet
		{
			get { return bet; }
			set { bet = value; }
		}

		private int[] points = new int[5];

		public int[] Points
		{
			get { return points; }
			set { points = value; }
		}

		public Darts(int id, string name, string surname, double bet, int[] points)
		{
			this.id = id;
			this.name = name;
			this.surname = surname;
			this.bet = bet;
			this.points = points;
		}
		
		public void AddPoint(int points, int poss)
		{
			Points[poss] = points;
			if(points == 10)
			{
				this.Bet += 100;
			}
		}

	}
}
