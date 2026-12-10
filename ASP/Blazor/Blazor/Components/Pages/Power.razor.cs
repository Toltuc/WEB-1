using System.Numerics;

namespace Blazor.Components.Pages
{
	public partial class Power
	{
		double number = 2;		//Основание степени
		int exponent = 10;		//Показатель степени
		string result = "1024";	//Результат возведения в степень

		void Calculate()
		{
			//Для целого основания и неотрицательной степени считаем точно (без потери разрядов):
			if (number == Math.Floor(number) && Math.Abs(number) < long.MaxValue && exponent >= 0)
			{
				result = BigInteger.Pow(new BigInteger(number), exponent).ToString();
			}
			else
			{
				result = Math.Pow(number, exponent).ToString();
			}
		}
	}
}
