using Microsoft.AspNetCore.Components;
using System.Numerics;

namespace Blazor.Components.Pages.Numerics
{
	public partial class NumericConverter
	{
		[Parameter, EditorRequired] public int FromBase { get; set; }	//Исходная система счисления (2, 10, 16)
		[Parameter, EditorRequired] public int ToBase { get; set; }		//Целевая система счисления (2, 10, 16)
		[Parameter] public string Title { get; set; } = "";

		const string DIGITS = "0123456789ABCDEF";

		string input = "";
		string output = "";
		string? error;

		string FromName => BaseName(FromBase);
		string ToName => BaseName(ToBase);
		string Placeholder => FromBase switch { 2 => "1010", 16 => "FF", _ => "255" };

		static string BaseName(int @base) => @base switch
		{
			2 => "Bin",
			10 => "Dec",
			16 => "Hex",
			_ => @base.ToString()
		};

		void Convert()
		{
			error = null;
			output = "";
			string text = input.Trim().Replace(" ", "");
			if (text.Length == 0) return;

			bool negative = text.StartsWith('-');
			if (negative) text = text.Substring(1);
			if (FromBase == 16 && text.StartsWith("0x", StringComparison.OrdinalIgnoreCase)) text = text.Substring(2);
			if (text.Length == 0) { error = "Введите число"; return; }

			//Перевод из исходной системы в число (BigInteger - без ограничения разрядности):
			BigInteger value = 0;
			foreach (char c in text.ToUpperInvariant())
			{
				int digit = DIGITS.IndexOf(c);
				if (digit < 0 || digit >= FromBase)
				{
					error = $"Символ '{c}' недопустим в системе счисления с основанием {FromBase}";
					return;
				}
				value = value * FromBase + digit;
			}

			//Перевод числа в целевую систему счисления:
			string result = "";
			if (value.IsZero) result = "0";
			while (value > 0)
			{
				result = DIGITS[(int)(value % ToBase)] + result;
				value /= ToBase;
			}
			output = (negative && result != "0" ? "-" : "") + result;
		}
	}
}
