using claims_api.Application.Interfaces;
using claims_api.Domain.Entites;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Formats.Asn1;

namespace claims_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClaimsController : ControllerBase
    {
        private readonly IClaimService _claimservice;

        public ClaimsController(IClaimService claimservice)
        {
            _claimservice = claimservice;
        }

        [Authorize(Roles = "admin")]
        [HttpPost("claims")]
        public async Task<ActionResult<ClaimResponse>> SubmitClaim([FromBody] Claim claim)
        {

            try 
            {
                var claimsubmission = await _claimservice.Submit(claim);
                if(claimsubmission.Status == "Rejected")
                {
                    return BadRequest(new ClaimResponse
                    {
                        claimID = claimsubmission.claimID,
                        Amount = claimsubmission.Amount,
                        Status = claimsubmission.Status,
                        errorMessage = "claim rejected"
                    });
                }
                return Ok(claimsubmission);
            }catch(Exception e)
            {
                return BadRequest(new ClaimResponse
                {
                    claimID = claim.ClaimId,
                    Amount = claim.EstimatedAmount,
                    Status = claim.Status,
                    errorMessage = e.ToString()
                });
            }
        }
    }
}