using claims_api.Infrastructure.Dbcontext;
using claims_api.Domain.Entites;
using claims_api.Application.Interfaces;

namespace claims_api.Infrastructure.Repos
{
    public class ClaimRepo : IClaimRepo
    {
        private readonly ClaimsDbContext _dbcontext;

        public ClaimRepo(ClaimsDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public async Task<ClaimResponse> SubmitClaim(Claim claim)
        {
            try
            {
                _dbcontext.Claims.Add(claim);

                await _dbcontext.SaveChangesAsync();

                return new ClaimResponse
                {
                    claimID = claim.ClaimId,
                    Amount = claim.EstimatedAmount,
                    Status = claim.Status
                };
            }
            catch (Exception e) 
            {
                return new ClaimResponse
                {
                    claimID = claim.ClaimId,
                    Amount = claim.EstimatedAmount,
                    Status = claim.Status,
                    errorMessage = e.Message
                };
            }
        }
    }
}
