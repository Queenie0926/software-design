using Exam3.Strategies;

namespace Exam3.Models
{
    public class Member
    {
        public int MemberId { get; set; }
        public string Name { get; set; }

        private LateFee _lateFeeStrategy;

        public Member(string name, LateFee lateFeeStrategy)
        {
            Name = name;
            _lateFeeStrategy = lateFeeStrategy;
        }

        public void SetLateFee(LateFee newStrategy)
        {
            _lateFeeStrategy = newStrategy;
        }

        public decimal CalculateFee(int days)
        {
            if (_lateFeeStrategy == null)
            {
                return 0m;
            }

            return _lateFeeStrategy.CalculateFee(days);
        }
    }
}