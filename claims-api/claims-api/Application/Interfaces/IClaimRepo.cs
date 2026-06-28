using claims_api.Domain.Entites;


namespace claims_api.Application.Interfaces
{
    public interface IClaimRepo
    {
        Task<ClaimResponse> SubmitClaim(Claim claim);

    }
}
