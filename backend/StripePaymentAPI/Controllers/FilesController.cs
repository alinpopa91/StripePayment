using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StripePayment.Domain.Interfaces;
using System.Security.Claims;

namespace StripePaymentAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FilesController : ControllerBase
    {
        private readonly IFilePurchaseService _filePurchaseService;

        public FilesController(IFilePurchaseService filePurchaseService)
        {
            _filePurchaseService = filePurchaseService;
        }

        [HttpGet("list")]
        public async Task<IActionResult> GetFiles()
        {
            var files = await _filePurchaseService.GetAvailableFilesAsync();
            return Ok(files);
        }

        [HttpPost("purchase")]
        [AllowAnonymous]
        public async Task<IActionResult> PurchaseFile([FromQuery] string fileId)
        {
            var userId = User?.FindFirstValue(ClaimTypes.NameIdentifier);
            var sessionUrl = await _filePurchaseService.CreatePurchaseSessionAsync(userId, fileId);

            if (string.IsNullOrWhiteSpace(sessionUrl))
                return NotFound("Fișierul nu există sau sesiunea nu a putut fi generată.");

            return Ok(new { url = sessionUrl });
        }

        [HttpGet("verify-download/{sessionId}")]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyAndDownload(string sessionId)
        {
            var result = await _filePurchaseService.VerifyAndDownloadAsync(sessionId);

            if (!result.Success)
                return BadRequest("Plata nereușită sau sesiune invalidă.");

            return File(result.FileContent, "application/pdf", result.FileName);
        }




    }
}
