using Microsoft.AspNetCore.Mvc;
using TheDivineTaste.Core.Interfaces;
using TheDivineTaste.Core.Models;
namespace TheDivineTaste.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AboutController : ControllerBase
    {
        private readonly IAboutService _aboutService;
        public AboutController(IAboutService aboutService)
        {
            _aboutService = aboutService;
        }
        [HttpGet("aboutInfo")]
        public async Task<IActionResult> GetInfo()
        {
            var result = await _aboutService.GetAboutInfoAsync();
            return Ok(result);
        }


        [HttpGet("aboutUs")]
        public async Task<IActionResult> GetAboutUsInfo()
        {
            var data = await _aboutService.GetAboutUsAsync();
            return Ok(data);
        }


        [HttpGet("allTestimonials")]
        public async Task<IActionResult> GetAllTestimonials()
        {
            var data = await _aboutService.GetAllTestimonialsAsync();
            return Ok(data);
        }

        [HttpGet("allChefs")]
        public async Task<IActionResult> GetAllChefs()
        {
            var data = await _aboutService.GetAllChefsAsync();
            return Ok(data);
        }

        [HttpGet("allGallery")]
        public async Task<IActionResult> GetAllGallery()
        {
            var data = await _aboutService.GetAllGalleryAsync();
            return Ok(data);
        }
    }
}
