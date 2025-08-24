using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreationalDP
{
	//Step 3: Creating Abstract Creator (CreditCardFactory)
	public abstract class CreditCardFactory
	{
		protected abstract ICreditCard MakeProduct();

		public ICreditCard CreateProduct()
		{
			return this.MakeProduct();
		}
	}

	//Step 4: Creating Concrete Creator (PlatinumFactory, MoneyBackFactory, and TitaniumFactory)
	public class MoneyBackFactory : CreditCardFactory
	{
		protected override ICreditCard MakeProduct()
		{
			ICreditCard product = new MoneyBack();
			return product;
		}
	}

	public class TitaniumFactory : CreditCardFactory
	{
		protected override ICreditCard MakeProduct()
		{
			ICreditCard product = new Titanium();
			return product;
		}
	}
}
