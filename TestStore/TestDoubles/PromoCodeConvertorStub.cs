using Store;

namespace TestStore.TestDoubles;

public class PromoCodeConvertorStub : IPromoCodeConvertor
{
    public PromoCodeConvertorStub(string promoCode, float discount, float minPrice)
    {
        PromoCode = promoCode;
        Discount = discount;
        MinPrice = minPrice;
    }
    
    public override void ConvertToDiscount()
    {
        
    }
}