namespace Exam3.Strategies
{
    public class StudentFee: LateFee
    {
        public decimal CalculateFee(int daysLate)
        {
            return daysLate * 2.00m;
        }
    }
}