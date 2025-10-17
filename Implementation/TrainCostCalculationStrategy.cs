using Prak6.Enums;
using Prak6.Interfaces;
using Prak6.Models;
using System.Text;

namespace Prak6.Implementation
{
    public class TrainCostCalculationStrategy : ICostCalculationStrategy
    {
        public string CalculateCost(Booking model)
        {
            var result = new StringBuilder();

            result.Append(model.CountOfTickets > 1 ? $"Стоимость ваших {model.CountOfTickets} билетов на " : "Стоимость вашего билета на ");

            var ticketPassenger = model.TicketType switch
            {
                TicketsType.Взрослый => "взрослого",
                TicketsType.Пенсионер => "пенсионера",
                TicketsType.Детский => "ребенка",
                _ => throw new NotImplementedException()
            };
            float ticketCost = (model.CountOfTickets * model.Destination * (int)model.TicketType * (int)model.ServiceType) / (int)model.TicketType;
            result.Append($"{model.TransportType.ToString()} {model.ServiceType} класса для {ticketPassenger} составляет {Math.Round(ticketCost, 2)} долларов");

            return result.ToString();
        }
    }
}
