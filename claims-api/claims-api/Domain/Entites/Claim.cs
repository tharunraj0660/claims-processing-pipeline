namespace claims_api.Domain.Entites
{
    public class Claim
    {
        private decimal _estimatedAmount;

        public Guid ClaimId { get; set; }
        public Guid CustomerId { get; set; } = Guid.NewGuid();
        public Guid PolicyId { get; set; } = Guid.NewGuid();
        public string ClaimType { get; set; }
        public decimal EstimatedAmount
        {
            get => _estimatedAmount;
            set
            {
                _estimatedAmount = value;
                Status = GetStatusBasedOnAmount(value);
            }
        }

        public DateTime? IncidentDate { get; set; }


        public string Status { get; private set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        private string GetStatusBasedOnAmount(decimal amount)
        {
            return amount < 1000 ? "Submitted" : "Rejected";
        }
    }


}
