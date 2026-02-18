using FreshdeskBackendAPI.Models;
using FreshdeskBackendAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FreshdeskBackendAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketsController : ControllerBase
    {
        private readonly FreshdeskService _service;

        public TicketsController(FreshdeskService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetTickets()
        {
            var result = await _service.GetTickets();
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTicket([FromBody] TicketCreateDto ticket)
        {
            var result = await _service.CreateTicket(ticket);
            return Ok(result);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTicket(long id, [FromBody] TicketUpdateDto ticket)
        {
            var response = await _service.UpdateTicket(id, ticket);
            var result = await response.Content.ReadAsStringAsync();

            return StatusCode((int)response.StatusCode, result);
        }




        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTicket(long id)
        {
            var response = await _service.DeleteTicket(id);
            var result = await response.Content.ReadAsStringAsync();

            return StatusCode((int)response.StatusCode, result);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetTicketById(long id)
        {
            var response = await _service.GetTicketById(id);
            var result = await response.Content.ReadAsStringAsync();

            return StatusCode((int)response.StatusCode, result);
        }
        [HttpGet("by-email/{email}")]
        public async Task<IActionResult> GetTicketsByEmail(string email)
        {
            var response = await _service.GetTicketsByEmail(email);
            var result = await response.Content.ReadAsStringAsync();
            return StatusCode((int)response.StatusCode, result);
        }

    }
}
