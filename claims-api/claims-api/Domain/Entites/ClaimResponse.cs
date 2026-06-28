using System.Security.Claims;

namespace claims_api.Domain.Entites
{
    public class ClaimResponse
    {
        public Guid claimID { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; }

        public string? errorMessage { get; set; }
    }
}
