namespace DocumentManagemenet.Core.Common.Helper;

public enum ActivationStatusEnum
{
    Waiting = 0,
    Active = 1,
    Passive = 2,
    Delete = 3
}
public enum ResultEnum
{
    Info = 0,
    Success = 1,
    Warning = 2,
    Error = 3
}
public static class CommonEnumHelper
{
    public static int EnumToInt(this ActivationStatusEnum value) => (int)value;
    public static int EnumToInt(this ResultEnum value) => (int)value;
    public static ActivationStatusEnum ToActivationStatusEnum(this int value)
    {
        ActivationStatusEnum foo = (ActivationStatusEnum)Enum.Parse(typeof(ActivationStatusEnum), value.ToString());
        if (!Enum.IsDefined(typeof(ActivationStatusEnum), foo) && !foo.ToString().Contains(","))
        {
            throw new InvalidOperationException(
                $"{value} is not an underlying value of the YourEnum enumeration."
            );
        }
        return foo;
    }
    public static ResultEnum ToResultEnum(this int value)
    {
        ResultEnum foo = (ResultEnum)Enum.Parse(typeof(ResultEnum), value.ToString());
        if (!Enum.IsDefined(typeof(ResultEnum), foo) && !foo.ToString().Contains(","))
        {
            throw new InvalidOperationException(
                $"{value} is not an underlying value of the YourEnum enumeration."
            );
        }
        return foo;
    }
}