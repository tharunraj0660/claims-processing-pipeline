using claims_api.Domain.Entites;

namespace claims_api.Application.Interfaces
{
    public interface IClaimService
    {
        Task<ClaimResponse> Submit(Claim claim);
    }
}
