namespace Services.Utils
{
    public static class CredentialValidator
    {
        public static (bool IsValid, string ErrorMessage) Validate(string email, string password, bool isRegistering = false)
        {
            if (!EmailValidator.IsValid(email))
            {
                return (false, "Invalid email format!");
            }

            if (isRegistering && (string.IsNullOrEmpty(password) || password.Length < 6))
            {
                return (false, "Password must be at least 6 characters!");
            }

            return (true, string.Empty);
        }
    }
}