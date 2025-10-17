using Prak6.Enums;
using Prak6.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace Prak6.Models
{
    public class Booking
    {
        public TransportType TransportType { get; set; } = TransportType.Самолет;

        [Range(0, int.MaxValue)]
        public int CountOfTickets { get; set; }
        public TicketsType TicketType { get; set; } = TicketsType.Взрослый;
        public ServicesType ServiceType { get; set; } = ServicesType.Эконом;
        [Range(0, int.MaxValue)]
        public int Destination { get; set; }
    }
}
