using Prak6.Enums;
using Prak6.Interfaces;

namespace Prak6.Models
{
    public class TravelBookingContext(ICostCalculationStrategy _costCalculationStrategy)
    {
        public ICostCalculationStrategy CostCalculationStrategy { get; set; } = _costCalculationStrategy;
        public string ShowCostOfTicket(Booking model)
            => CostCalculationStrategy.CalculateCost(model);
    }
}
