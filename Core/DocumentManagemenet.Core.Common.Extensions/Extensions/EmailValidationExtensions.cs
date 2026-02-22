using System.Net.Mail;

namespace DocumentManagemenet.Core.Common.Extensions.Extensions;

public static class EmailValidationExtensions
{
    /// <summary>
    /// mail adress format control 
    /// </summary>
    /// <param name="email"></param>
    /// <returns></returns>
    public static bool IsValidEmail(this string email)
    {
        var valid = true;
        try
        {
            var emailAddress = new MailAddress(email);
        }
        catch
        {
            valid = false;
        }
        return valid;
    }

}
