namespace Store;

public abstract class IPromoCodeConvertor
{
    private string promoCode;
    private float discount;
    private float minPrice;
    
    public string PromoCode
    {
        get { return promoCode; }
        set { promoCode = value; }
    }
    public float Discount
    {
        get { return discount; }
        set { discount = value; }
    }
    public float MinPrice
    {
        get { return minPrice; }
        set { minPrice = value; }
    }
    
    
    public abstract void ConvertToDiscount();
}