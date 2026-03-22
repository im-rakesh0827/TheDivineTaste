using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TheDivineTaste.Core.Models;
using TheDivineTaste.Core.Interfaces;
namespace TheDivineTaste.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenuController : ControllerBase
    {
        private readonly IMenuService _menuService;

        public MenuController(IMenuService MenuService)
        {
            _menuService = MenuService;
        }

        [HttpGet("getMenu")]
        public async Task<IActionResult> GetMenu()
        {
            var data = await _menuService.GetMenuAsync();
            return Ok(data);
        }
        [HttpGet("getSpecialMenu")]
        public async Task<IActionResult> GetSpecials()
        {
            var data = await _menuService.GetSpecialsAsync();
            return Ok(data);
        }
    }
}