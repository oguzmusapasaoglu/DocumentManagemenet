using Newtonsoft.Json;

public static class Toolkit
{
    public static List<TResult> FromJson<TResult>(this string jsonData) where TResult : class
    {
        return jsonData.IsNotNullOrEmpty() ? JsonConvert.DeserializeObject<List<TResult>>(jsonData)
            : new List<TResult>();
    }

    public static string ToJson<TRequest>(this TRequest data) where TRequest : class
    {
        return JsonConvert.SerializeObject(data);
    }

    public static int ToInt(this bool value)
    {
        return value ? 1 : 0;
    }

    public static bool IsNullOrEmpty(this object value)
    {
        return value == null || value.ToString().Trim() == string.Empty;
    }

    public static bool IsNullOrEmpty(this DateTime? value)
    {
        return value == null || value.ToString().Trim() == string.Empty || value <= DateTime.MinValue;
    }

    public static bool IsNullOrEmpty(this DateOnly? value)
    {
        return value == null || value.ToString().Trim() == string.Empty || value <= DateOnly.MinValue;
    }

    public static bool IsNullOrLessOrEqToZero(this object value)
    {
        return value == null || value.ToLong() <= 0;
    }

    public static bool IsNotNullOrLessOrEqToZero(this object value)
    {
        return value != null && value.ToLong() >= 0;
    }

    public static bool IsNotNullOrEmpty(this object value)
    {
        return value == null || value.ToString().Trim() == string.Empty ? false : true;
    }

    public static bool DataIsNullOrEmpty<TData>(this IQueryable<TData> data) where TData : class
    {
        return data == null || !data.Any() || data.Count() <= 0;
    }

    public static bool DataIsNullOrEmpty<TData>(this IEnumerable<TData> data) //where TData : class
    {
        return data == null || !data.Any();
    }

    public static int ToInt(this object value)
    {
        int ParmOut;
        return int.TryParse(value.ToString(), out ParmOut)
            ? ParmOut
            : 0;
    }

    public static int? ToNullOrInt(this object value)
    {
        if (value == null)
            return null;
        int ParmOut;
        return int.TryParse(value.ToString(), out ParmOut)
            ? ParmOut
            : null;
    }

    public static long ToLong(this object value)
    {
        long ParmOut;
        return long.TryParse(value.ToString(), out ParmOut)
            ? ParmOut
            : 0;
    }

    public static decimal ToDecimal(this object value)
    {
        decimal ParmOut;
        return decimal.TryParse(value.ToString(), out ParmOut)
            ? ParmOut
            : 0;
    }
    public static decimal ToDecimal(this string value)
    {
        decimal ParmOut;
        return decimal.TryParse(value.ToString(), out ParmOut)
            ? ParmOut
            : 0;
    }

    public static bool IsDecimal(this string value)
    {
        decimal ParmOut;
        return decimal.TryParse(value.ToString(), out ParmOut);
    }

    public static float ToFloat(this string value)
    {
        float ParmOut;
        return float.TryParse(value.ToString(), out ParmOut)
            ? ParmOut
            : 0;
    }

    public static bool IsFloat(this string value)
    {
        if (value.IsNullOrEmpty())
            return false;
        float ParmOut;
        return float.TryParse(value.ToString(), out ParmOut);
    }

    public static int AgeCalculator(this DateTime value)
    {
        if (value.IsNullOrEmpty() || value == DateTime.MinValue)
            return 0;

        TimeSpan ts;
        ts = DateTime.Now.Date.Subtract(value);
        return Convert.ToInt32(ts.TotalDays) / 365;
    }

    public static int AbsoluteValueOfDifference(int value1, int value2)
    {
        var result = value1 - value2;
        return Math.Abs(result);
    }

    public static double AbsoluteValueOfDifference(double value1, double value2)
    {
        var result = value1 - value2;
        return Math.Abs(result);
    }
}