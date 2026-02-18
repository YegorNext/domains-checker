using Microsoft.AspNetCore.Mvc;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DomainController : ControllerBase
    {
        private readonly IHttpsChecker _httpsChecker;

        public DomainController(IHttpsChecker httpsChecker)
        {
            _httpsChecker = httpsChecker;
        }

        public class DomainCheckRequest
        {
            public List<string> Domains { get; set; }
        }

        [HttpPost("check-list")]
        public async Task<IActionResult> CheckList([FromBody] DomainCheckRequest request)
        {
            if (request?.Domains == null || !request.Domains.Any())
                return BadRequest("Domain list is empty");

            var tasks = request.Domains
                .Where(d => !string.IsNullOrWhiteSpace(d))
                .Select(d => _httpsChecker.CheckAsync(d));

            var results = await Task.WhenAll(tasks);

            return Ok(results);
        }
    }
}
