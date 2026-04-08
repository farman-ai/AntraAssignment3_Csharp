namespace ModularApp
{
    public interface IStudentService : IPersonService
    {
        decimal CalculateGPA();
    }
}