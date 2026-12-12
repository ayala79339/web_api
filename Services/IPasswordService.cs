namespace Services
{
    public interface IPasswordService
    {
        int GetStrength(string password);
    }
}
