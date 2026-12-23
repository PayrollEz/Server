public static class Validators
{
    // Validate string: not empty, min lenght and max lenght
    public static void ValidateString(string value, int minLenght, int maxLenght)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Value cannot be empty");
        }
        if (value.Length < minLenght)
        {
            throw new ArgumentException($"Value cannot be shorter than {minLenght} characters");
        }
        if (value.Length > maxLenght)
        {
            throw new ArgumentException($"Value cannot exceed {maxLenght} characters");
        }
    }

    // Validate int: higher than min, do not exceed max, int type 
    public static void ValidateInt(int value, int min, int max)
    {
        if (value < min)
        {
            throw new ArgumentException($"Value cannot be minor than {min}");
        }
        if (value > max)
        {
            throw new ArgumentException($"Value cannot higher than {max}");
        }
        if (value.GetType() != typeof(int))
        {
            throw new ArgumentException("Value must be an integer");
        }
    }

    // Validate email: not empty and valid email format
    public static void ValidateEmail(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Email cannot be empty");

        try
        {
            var address = new System.Net.Mail.MailAddress(value);

            if (address.Address != value)
                throw new ArgumentException("Invalid email format");
        }
        catch (FormatException)
        {
            throw new ArgumentException("Invalid email format");
        }
    }

    // Validate phone: not empty and exactly 10 digits
    public static void ValidatePhone(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Phone cannot be empty");

        if (value.Length != 10 || !value.All(char.IsDigit))
            throw new ArgumentException("Phone must contain exactly 10 digits");
    }

    // Validate date only: date between min date and max date limits
    public static void ValidateDateOnly(DateOnly value, DateOnly? min = null, DateOnly? max = null)
    {
        if (min.HasValue && value < min.Value)
            throw new ArgumentException($"Date cannot be before {min}");

        if (max.HasValue && value > max.Value)
            throw new ArgumentException($"Date cannot be after {max}");
    }
}