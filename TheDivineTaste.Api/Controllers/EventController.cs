using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Mvc;
using TheDivineTaste.Core.Interfaces;
using TheDivineTaste.Core.Models;

namespace TheDivineTaste.Api.Controllers
{
    [Route("api/[controller]")]
    public class EventController : Controller
    {
        private readonly IEventService _eventService;
        private readonly ILogger<EventController> _logger;

        public EventController(IEventService eventService, ILogger<EventController> logger)
        {
            _eventService = eventService;
            _logger = logger;
        }

        [HttpGet("getAllEvents")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _eventService.GetEventsAsync();
            return Ok(result);
        } 
    }
}