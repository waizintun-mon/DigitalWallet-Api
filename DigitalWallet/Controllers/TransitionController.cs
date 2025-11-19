using DigitalWallet.BL;
using DigitalWallet.DA.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DigitalWallet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransitionController : ControllerBase
    {
        private readonly TransitionService _transitionService;

        public TransitionController(TransitionService transitionService)
        {
            _transitionService = transitionService;
        }

        [HttpGet("{PageNo}/{PageSize}")]
        public async Task<IActionResult> GetTransitions(int PageNo, int PageSize)
        {
            var lst = await _transitionService.TransitionListAsync(PageNo, PageSize);
            return Ok(lst);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTransition(TransitionCreateRequestModel request)
        {
            var newTransition = await _transitionService.CreateTransition(request);
            return Ok(newTransition);
        }
    }
}
