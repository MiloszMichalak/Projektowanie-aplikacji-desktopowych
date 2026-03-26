using WpfDiMvvmPiaty.domain.service;

namespace WpfDiMvvmPiaty.data.service;

public class ZlotaDiscount : IDiscountPolicy
{
    public decimal ApplyDiscount(decimal price, int hours)
    {
        if (hours >= 5)
        {
            return (price * hours) * 0.2m;
        }
        return 0;
    }
}