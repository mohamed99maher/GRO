using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartAdaptiveLearningPlatform.BLL;
using SmartAdaptiveLearningPlatform.Common;
using System.Security.Claims;

namespace SmartAdaptiveLearningPlatform.API.Controllers
{
    [Authorize]  
    [Route("api/[controller]")]
    [ApiController]
    public class CertificatesController : ControllerBase
    {
        private readonly ICertificateService _certificateService;
        public CertificatesController(ICertificateService certificateService)
        {
            _certificateService = certificateService;
        }
        [HttpPost("generate-certificate")]
        public async Task<ActionResult<GeneralResult<CertificateResponseDto>>> GetCertificate([FromBody] CertificateRequestDto request)
        {
            var studentId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(studentId))
            {
                return Unauthorized(GeneralResult<CertificateResponseDto>.FailResult("Login first"));
            }

            var result = await _certificateService.GenerateCertificateAsync(studentId, request.CourseId);

            if (!result.Success)
            {
                return BadRequest(result); 
            }

            return Ok(result); 
        }
        [HttpGet("download-certificate/{code}")]
        public async Task<ActionResult<GeneralResult<CertificateResponseDto>>> DownloadCertificate(string code)
        {
            var studentId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(studentId))
            {
                return Unauthorized(GeneralResult<CertificateResponseDto>.FailResult("Login first"));
            }
            var result = await _certificateService.DownloadCertificateByCodeAsync(code, studentId);
            if (!result.Success)
            {
                return NotFound(result); 
            }
            return Ok(result);
        }

    }

}

