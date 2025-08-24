using CreationalDP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPatterns
{
	class Program
	{
		static void Main(string[] args)
		{
			//Step 5: Consuming the Factory Method in the Client Code:
			var moneybackFactory = new MoneyBackFactory();
			var moneybackCC = moneybackFactory.CreateProduct();
			Console.WriteLine($"{moneybackCC.GetCardType()}");

			Console.ReadKey();
		}
	}
}
