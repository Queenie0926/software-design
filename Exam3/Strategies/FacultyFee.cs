namespace Exam3.Strategies
{
    public class FacultyFee: LateFee
    {
        public decimal CalculateFee(int daysLate)
        {
            return daysLate * 0.50m;
        }
    }
}