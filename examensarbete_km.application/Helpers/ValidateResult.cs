namespace examensarbete_km.application.Helpers;

public class ValidateResult
{
    public bool Valid { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;

    public static ValidateResult IsValid()
    {
        return new ValidateResult
        {
            Valid = true
        };
    }

    public static ValidateResult IsNotValid(string errorMessage)
    {
        return new ValidateResult
        {
            Valid = false,
            ErrorMessage = errorMessage
        };
    }
}
