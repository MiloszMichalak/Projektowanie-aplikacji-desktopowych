namespace WpfDiMvvmPiaty.domain.service;

public interface IDiscountPolicy
{
    decimal ApplyDiscount(decimal price, int hours);
}