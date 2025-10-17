using Prak6.Models;

namespace Prak6.Interfaces
{
    public interface ICostCalculationStrategy
    {
        string CalculateCost(Booking model);
    }
}
