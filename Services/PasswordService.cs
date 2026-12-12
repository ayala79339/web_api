namespace Services
{
    public class PasswordService : IPasswordService
    {
        public int GetStrength(string password)
        {
            if (string.IsNullOrEmpty(password))
                return 0;
            return Zxcvbn.Core.EvaluatePassword(password).Score;
        }
    }
}
