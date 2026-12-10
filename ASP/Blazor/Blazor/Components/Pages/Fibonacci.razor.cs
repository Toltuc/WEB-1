using System.Numerics;

namespace Blazor.Components.Pages
{
	public partial class Fibonacci
	{
		int n = 0;										//Количество выводимых чисел
		List<BigInteger> row = new List<BigInteger>();	//Ряд Фибоначчи

		void Calculate()
		{
			row = new List<BigInteger>();
			BigInteger a = 0, b = 1;
			for (int i = 0; i < n; i++)
			{
				row.Add(a);
				(a, b) = (b, a + b);
			}
		}
	}
}
