using Store.Exceptions;

namespace Store;

public class Cart
{
    private float totalPrice;
    private int itemCount;
    private bool discountApplied = false;
    private bool isCartCheckedOut = false;
    
    public float TotalPrice { get; private set; }
    public int ItemCount { get; private set; }
    public bool DiscountApplied
    {
        get => discountApplied;
        set => discountApplied = value;
    }

    public bool IsCartCheckedOut => isCartCheckedOut;

    public void AddItem(float price)
    {
        if (price <= 0)
            throw new InvalidPriceException();
        if(IsCartCheckedOut)
            throw new CartCheckedOutException();
        
        TotalPrice += price;
        ItemCount++;
    }

    public void ApplyDiscount(IPromoCodeConvertor promoCodeConvertor)
    {
        // Check cart state first
        if(IsCartCheckedOut)
            throw new CartCheckedOutException();
        
        if(DiscountApplied)
            throw new DiscountAlreadyAppliedException();
        
        // Convert promo code to discount
        promoCodeConvertor.ConvertToDiscount();
        
        // discount applying logic
        if(TotalPrice < promoCodeConvertor.MinPrice)
            throw new InvalidPriceException();

        if (promoCodeConvertor.Discount == 0)
            throw new InvalidPromoCodeException();


        // Apply discount
        TotalPrice = TotalPrice - (TotalPrice * promoCodeConvertor.Discount / 100);
        discountApplied = true;

    }

    public void ApplyDiscountWithLogging(IPromoCodeConvertor promoCodeConvertor, ILogger logger)
    {
        // Check cart state first
        if(IsCartCheckedOut)
        {
            logger.Log("Cart is already checked out");
            throw new CartCheckedOutException();
        }
        
        if(DiscountApplied)
        {
            logger.Log("A discount has already been applied to cart");
            throw new DiscountAlreadyAppliedException();
        }
        
        // Convert promo code to discount
        promoCodeConvertor.ConvertToDiscount();
        logger.Log($"Promo code converted. Discount: {promoCodeConvertor.Discount}%, MinPrice: {promoCodeConvertor.MinPrice}");
        
        // discount applying logic
        if(TotalPrice < promoCodeConvertor.MinPrice)
        {
            logger.Log($"Total price {TotalPrice} is below minimum price {promoCodeConvertor.MinPrice}");
            throw new InvalidPriceException();
        }

        if (promoCodeConvertor.Discount == 0)
        {
            logger.Log("Invalid promo code: discount is 0");
            throw new InvalidPromoCodeException();
        }


        // Apply discount
        float originalPrice = TotalPrice;
        TotalPrice = TotalPrice - (TotalPrice * promoCodeConvertor.Discount / 100);
        discountApplied = true;
        logger.Log($"Discount applied successfully. Original price: {originalPrice}, New price: {TotalPrice}");
    }
    
    public void Checkout()
    {
        if(IsCartCheckedOut)
            throw new CartCheckedOutException();
        
        TotalPrice = 0;
        ItemCount = 0;
        DiscountApplied = false;
        
        isCartCheckedOut = true;
    }
    
    public void CheckoutWithLogging(ILogger logger)
    {
        if(IsCartCheckedOut)
        {
            logger.Log("Cart is already checked out");
            throw new CartCheckedOutException();
        }
        
        logger.Log($"Checking out cart. Total price: {TotalPrice}, Item count: {ItemCount}, Discount applied: {DiscountApplied}");
        
        TotalPrice = 0;
        ItemCount = 0;
        DiscountApplied = false;
        
        isCartCheckedOut = true;
        
        logger.Log("Checkout completed successfully. Cart has been reset.");
    }
}