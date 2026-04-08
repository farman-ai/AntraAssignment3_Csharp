namespace ModularApp
{
    public interface IInstructorService : IPersonService
    {
        decimal CalculateBonus();
    }
}