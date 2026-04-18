namespace WebApplication2.Services;

public static class NumberTranslator
{
    private static readonly string[] Units = { "нуль", "один", "два", "три", "чотири", "п'ять", "шість", "сім", "вісім", "дев'ять" };
    private static readonly string[] From10To19 = { "десять", "одинадцять", "дванадцять", "тринадцять", "чотирнадцять", "п'ятнадцять", "шістнадцять", "сімнадцять", "вісімнадцять", "дев'ятнадцять" };
    private static readonly string[] Tens = { "", "", "двадцять", "тридцять", "сорок", "п'ятдесят", "шістдесят", "сімдесят", "вісімдесят", "дев'яносто" };
    private static readonly string[] Hundreds = { "", "сто", "двісті", "триста", "чотириста", "п'ятсот", "шістсот", "сімсот", "вісімсот", "дев'ятсот" };

    public static string Translate(int number)
    {
        if (number == 0) return Units[0];

        string result = "";
        if (number < 0)
        {
            result = "мінус ";
            number = Math.Abs(number);
        }

        if (number == 100000) return result + "сто тисяч";

        int thousands = number / 1000;
        int remainder = number % 1000;

        if (thousands > 0)
        {
            result += ConvertPart(thousands, true) + " ";
            if (thousands % 10 == 1 && thousands % 100 != 11) result += "тисяча ";
            else if (thousands % 10 >= 2 && thousands % 10 <= 4 && (thousands % 100 < 10 || thousands % 100 >= 20)) result += "тисячі ";
            else result += "тисяч ";
        }

        result += ConvertPart(remainder, false);
        return result.Trim();
    }

    private static string ConvertPart(int n, bool isThousands)
    {
        string part = "";
        part += Hundreds[n / 100] + " ";
        n %= 100;

        if (n >= 10 && n <= 19)
        {
            part += From10To19[n - 10] + " ";
        }
        else
        {
            part += Tens[n / 10] + " ";
            int unit = n % 10;
            if (unit > 0)
            {
                if (isThousands && unit == 1) part += "одна ";
                else if (isThousands && unit == 2) part += "дві ";
                else part += Units[unit] + " ";
            }
        }
        return part.Trim();
    }
}