using WpfDiMvvmPiaty.domain.service;

namespace WpfDiMvvmPiaty.data.service;

public class PriceForHourService : IPricingService
{
    public double CalculatePrice(int hours)
    {
        return 30.5 * hours;
    }
}