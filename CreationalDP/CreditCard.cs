using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreationalDP
{
	//Step 1: Creating Product Interface (CreditCard)
	public interface ICreditCard
    {
		string GetCardType();
        int GetCreditLimit();
        int GetAnnualCharge();
    }

	//Step 2: Creating Concrete Products (MoneyBack, Titanium, and Platinum)
	public class MoneyBack : ICreditCard
	{
		public int GetAnnualCharge()
		{
			throw new NotImplementedException();
		}

		public string GetCardType()
		{
			return "MoneyBack";
		}

		public int GetCreditLimit()
		{
			return 5000;
		}
	}

	public class Titanium : ICreditCard
	{
		public int GetAnnualCharge()
		{
			throw new NotImplementedException();
		}

		public string GetCardType() => "Titanium";

		public int GetCreditLimit()
		{
			return 10000;
		}
	}
}


