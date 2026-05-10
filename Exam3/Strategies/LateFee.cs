namespace Exam3.Strategies
{
    public interface LateFee
    {
        decimal CalculateFee(int daysLate);
    }
}