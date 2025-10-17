using Microsoft.AspNetCore.Mvc;
using Prak6.Enums;
using Prak6.Implementation;
using Prak6.Interfaces;
using Prak6.Models;
using System.Text;

namespace Prak6.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ApiController() : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult<string>> BuyTickets(Booking model)
        {
            ICostCalculationStrategy _strategy = model.TransportType switch
            {
                TransportType.Самолет => new AirplaneCostCalculationStrategy(),
                TransportType.Поезд => new TrainCostCalculationStrategy(),
                TransportType.Автобус => new BusCostCalculationStrategy(),
                _ => throw new NotImplementedException()
            };
            TravelBookingContext _context = new TravelBookingContext(_strategy);
            return Ok(_context.ShowCostOfTicket(model));
        }


        [HttpGet("available-transports")]
        public async Task<IActionResult> GetAllEnumListsAsync()
        {
            var services = Enum.GetValues(typeof(ServicesType))
                .Cast<ServicesType>()
                .Select(s => new
                {
                    Id = (int)s,
                    Name = s.ToString()
                })
                .ToList();

            var transports = Enum.GetValues(typeof(TransportType))
                .Cast<TransportType>()
                .Select(t => new
                {
                    Id = (int)t,
                    Name = t.ToString()
                })
                .ToList();

            var tickets = Enum.GetValues(typeof(TicketsType))
                .Cast<TicketsType>()
                .Select(tt => new
                {
                    Id = (int)tt,
                    Name = tt.ToString()
                })
                .ToList();

            return Ok(new
            {
                Services = services,
                Transports = transports,
                Tickets = tickets
            });
        }

    }
}
