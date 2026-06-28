using claims_api.Application.Interfaces;
using claims_api.Domain.Entites;

namespace claims_api.Application.Services
{
    public class ClaimService:IClaimService
    {
        private readonly IClaimRepo _claimRepo;

        public ClaimService(IClaimRepo claimRepo)
        {
            _claimRepo = claimRepo;
        }

        public async Task<ClaimResponse> Submit(Claim claim)
        {
            var claimsubmission = await _claimRepo.SubmitClaim(claim);
            return claimsubmission;
        }
    }
}
