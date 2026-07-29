using Evintify.Data;
using Evintify.DTOs;
using Evintify.Models;
using Evintify.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Evintify.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventController : ControllerBase
    {
        private readonly AppDataContext _context;
        private readonly AuthService _authService;
        public EventController(AppDataContext context, AuthService auth)
        {
            _context = context;
            _authService = auth;
        }
        [HttpGet]
        public IActionResult getall()
        {
            List<GetEventDto> result = new List<GetEventDto>();
            foreach (var item in _context.Events)
            {

                GetEventDto eventDto = new GetEventDto();
                eventDto.date = item.date;
                eventDto.EventId = item.EventId;
                eventDto.AvilableTickets = item.AvilableTickets;
                eventDto.Description = item.Description;
                eventDto.providerName = item.Provider.Name;

                result.Add(eventDto);
            }

            return Ok(result);

        }
        [HttpGet("{id}")]
        public IActionResult get(int id)
        {
            var result = _context.Events
                .Include(e => e.Provider)
                .FirstOrDefault(x => x.EventId == id);

            if (result == null) return BadRequest();
            GetEventDto info = new GetEventDto();
            info.date = result.date;
            info.EventId = result.EventId;
            info.Location = result.Location;
            info.AvilableTickets = result.AvilableTickets;
            info.Description = result.Description;
            info.providerName = result.Provider.Name;

            return Ok(info);
        }
        [HttpPost]
        [Authorize(Roles = "Provider,Admin")]
        public IActionResult addEvent(AddEventDto info)
        {
            if (info == null) return BadRequest();
            Event newEV = new Event();
            newEV.date = info.date;
            newEV.Title = info.Title;
            newEV.AvilableTickets = info.AvilableTickets;
            newEV.Description = info.Description;
            newEV.Type = info.Type;
            newEV.Location = info.Location;
            newEV.TotalTickets = info.TotalTickets;
            var providerId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            newEV.ProviderId = providerId;

            _context.Events.Add(newEV);
            _context.SaveChanges();
            return Ok();
        }
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin , Provider")]

        public IActionResult edit(int id, AddEventDto addEventDto)
        {
            if (addEventDto == null) return BadRequest();

            var even = _context.Events.FirstOrDefault(x => x.EventId == id);
            if (even == null) return NotFound("Event not found.");

            even.date = addEventDto.date;
            even.Title = addEventDto.Title;
            even.Description = addEventDto.Description;
            even.Type = addEventDto.Type;
            even.Location = addEventDto.Location;
            even.TotalTickets = addEventDto.TotalTickets;
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            if (even.ProviderId != userId) return Forbid();
            _context.SaveChanges();
            return Ok();
        }
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult deleate(int id)
        {
            var wq = _context.Events.FirstOrDefault(e => e.EventId == id);
            if (wq == null) return NotFound();
            _context.Events.Remove(wq);
            _context.SaveChanges();
            return Ok();
        }





    }
}
