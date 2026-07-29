using Evintify.Data;
using Evintify.DTOs;
using Evintify.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Evintify.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketController : ControllerBase
    {
        private readonly AppDataContext _db;
        public TicketController(AppDataContext db)
        {
            _db = db;
        }
        [HttpPost("{eventId}")]
        [Authorize(Roles = "Customer")]
        public IActionResult newTicket(int eventId)
        {
            
            var result = _db.Events.FirstOrDefault(x => x.EventId == eventId);
            if (result == null) { return NotFound(); }
            if (result.AvilableTickets <= 0) { return BadRequest("no tickets avilable"); }
            Ticket ticket = new Ticket();
            ticket.States = Enums.TicketsStates.Avelable;
            ticket.EventId = eventId;
            ticket.PayDate = DateTime.Now;
            ticket.Price = result.Price;
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            ticket.UserId = userId; // set the FK directly, don't load the whole User object
            result.AvilableTickets--;
            _db.Tickets.Add(ticket);
            _db.SaveChanges();
            return Ok();
        }
        [HttpGet("my-tickets")]
        [Authorize]
        public IActionResult MyTickets()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var tickets = _db.Tickets.Where(x => x.UserId == userId).ToList();
            List<TicketRsponceDto> result = new List<TicketRsponceDto>();
            foreach (var ticket in tickets)
            {
                TicketRsponceDto add = new TicketRsponceDto();
                add.price = ticket.Price;
                add.EventId = ticket.EventId;
                add.paydate = ticket.PayDate;
                add.States = ticket.States;

            }
            return Ok(result);
        }

        [HttpPut("{id}/cancel")]
        [Authorize]
        public IActionResult CancelTicket(int id)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var ticket = _db.Tickets.FirstOrDefault(x => x.id == id);
            if (ticket == null) return NotFound("Ticket not found.");

            // ownership check — is this ticket yours?
            if (ticket.UserId != userId) return Forbid();

            // get the event and give the ticket back
            var ev = _db.Events.FirstOrDefault(x => x.EventId == ticket.EventId);
            if (ev != null) ev.AvilableTickets++;

            ticket.States = Enums.TicketsStates.cancelled;
            _db.SaveChanges();
            return Ok("Ticket cancelled.");
        }
    }
}
