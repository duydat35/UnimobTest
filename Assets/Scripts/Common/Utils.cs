using System.Globalization;

public static class Utils
{
    public static string ConverMoney(long money)
    {
        return money.ToString("###,###,###,###");
    }

    public static string FormatMoney(long money)
    {
        if (money < 1000)
            return money.ToString();

        string[] suffix = { "K", "M", "B", "T" };
        double value = money;
        int index = -1;

        while (value >= 1000 && index < suffix.Length - 1)
        {
            value /= 1000;
            index++;
        }

        return value.ToString("0.#", CultureInfo.InvariantCulture) + suffix[index];
    }
}
