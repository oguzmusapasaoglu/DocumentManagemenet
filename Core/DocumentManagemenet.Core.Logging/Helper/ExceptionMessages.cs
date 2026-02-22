namespace DocumentManagemenet.Core.Logging.Helper;

public static class ExceptionMessages
{
    #region BasicExceptionMessages
    public const string ServiceConnectionError = "Service connection doesn't work!";
    public const string DbConnectionError = "Database connection failed!";
    public const string UnexpectedSystemError = "Unexpected system error!";
    public const string DataNotFound = "Data not found!";
    public const string DataIsInUse = "Data is in use!";
    public const string ProcessFailedResult = "Unexpected process error!";
    public const string TokenException = "Invalid Token!";
    public const string AccessTokenExpiredError = "Access Token has expired!";
    public const string RefreshTokenExpiredError = "Refresh Token has expired!";
    public const string JsonParseException = "JSON parse error!";
    public const string InvalidTokenType = "Invalid token type";
    public const string TokenValidationFailed = "Token validation failed";
    #endregion

    #region SpecificExceptionMessages
    public const string LoginError = "Incorrect username or password!";
    public const string AccountBlockedError = "Your account was blocked because you entered the wrong password too many times! Contact your administrator!";
    public const string EmailNotValid = "Invalid e-mail format!";
    public const string EmailApprovalError = "Please confirm your email address.";
    public const string ApprovalCodeError = "Invalid approval code!";
    public const string ApprovalCodeExpirationDateError = "The approval code has expired!";
    public const string AgeApprovalError = "You must be over 18 years old!";
    public const string UnauthorizedAccess = "Unauthorized Access!";
    public const string CompanyHasBeenAlreadyDeclined = "The company approval request has been already declined.";
    public const string ServiceNotAvailableToYou = "Unfortunately our service is not yet available to you.";
    public const string ModelBlankError = "The model is empty. Please fill all the fields!";
    public const string EmptyField = "Some field is empty!";
    public const string PasswordNotMatch = "Password fields does not match!";
    public const string PasswordNotMatchStantard = "Expected parameter in header does not found!";
    public const string IncorrectOldPassword = "Incorrect old password!";
    public const string PasswordExpiredError = "Your password has expired! Please change your password!";
    public const string RefreshTokenNotFoundError = "Refresh token cookies not found!";
    #endregion

    #region ParameterizedExceptionMessages
    public static string MaxLengthError(string fieldName, int maxLength) =>
   string.Format("The {0} field cannot exceed {1} characters!", fieldName, maxLength);

    public static string MinLengthError(string fieldName, int minLength) =>
        string.Format("The {0} field cannot be less than {1} characters!", fieldName, minLength);

    public static string RequiredField(string fieldName) =>
        string.Format("The {0} field is required!", fieldName);

    public static string IsInUse(string tableName) =>
        string.Format("The {0} record could not be created! Data in use!", tableName);

    public static string UnauthorizedAccessUserID(int userId) =>
        string.Format("Unauthorized Access. User Id : {0}", userId);

    public static string UnauthorizedAccessData(string dataName) =>
        string.Format("Unauthorized Access. Field: {0}", dataName);

    public static string GreaterThanError(int parmSize) =>
        string.Format("Must be greater than {0}", parmSize);

    public static string LengthError(string fieldName, int length) =>
        string.Format("The {0} field cannot exceed {1} characters!", fieldName, length);

    public static string DataNotMatch(string fieldName) =>
        string.Format("Does not match {0}", fieldName);
    #endregion
}
