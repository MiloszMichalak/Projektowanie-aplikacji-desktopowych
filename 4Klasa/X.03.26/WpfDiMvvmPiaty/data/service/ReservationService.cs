using WpfDiMvvmPiaty.domain.repository;
using WpfDiMvvmPiaty.domain.service;

namespace WpfDiMvvmPiaty.data.service;

public class ReservationService(
    IPricingService pricingService, 
    IDiscountPolicy discountPolicy, 
    IRoomRepository roomRepository
) {
    public double ObliczCene(int hours)
    {
        return pricingService.CalculatePrice(hours);
    }

    public decimal ObliczObnizke(int price, int hours)
    {
        return discountPolicy.ApplyDiscount(price, hours);
    }
}