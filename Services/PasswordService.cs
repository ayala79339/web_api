namespace Services
{
    public class PasswordService : IPasswordService
    {
        //The assignment asks to keep the password strength parameter in appsettings and read it with IConfiguration: where is it read?
        public int GetStrength(string password)
        {
            if (string.IsNullOrEmpty(password))
                return 0;
            return Zxcvbn.Core.EvaluatePassword(password).Score;
        }
    }
}
