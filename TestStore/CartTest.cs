﻿using Store;
using Store.Exceptions;
using TestStore.TestDoubles;
using Moq;

namespace TestStore;

public class CartTests
{
    private readonly Cart _cart;

    public CartTests()
    {
        _cart = new Cart();
    }

    #region AddItem Tests
    
    [Fact]
    public void AddItem_WithValidPrice_IncreasesTotalPriceAndItemCount()
    {
        // Arrange
        float itemPrice = 100.0f;

        // Act
        _cart.AddItem(itemPrice);

        // Assert
        Assert.Equal(100.0f, _cart.TotalPrice);
        Assert.Equal(1, _cart.ItemCount);
    }

    [Fact]
    public void AddItem_MultipleItems_AccumulatesTotalPriceAndItemCount()
    {
        // Arrange & Act
        _cart.AddItem(50.0f);
        _cart.AddItem(30.0f);
        _cart.AddItem(20.0f);

        // Assert
        Assert.Equal(100.0f, _cart.TotalPrice);
        Assert.Equal(3, _cart.ItemCount);
    }

    [Fact]
    public void AddItem_WithZeroPrice_ThrowsInvalidPriceException()
    {
        // Act & Assert
        Assert.Throws<InvalidPriceException>(() => _cart.AddItem(0));
    }

    [Fact]
    public void AddItem_WithNegativePrice_ThrowsInvalidPriceException()
    {
        // Act & Assert
        Assert.Throws<InvalidPriceException>(() => _cart.AddItem(-10.0f));
    }

    [Fact]
    public void AddItem_AfterCheckout_ThrowsCartCheckedOutException()
    {
        // Arrange
        _cart.AddItem(100.0f);
        _cart.Checkout();

        // Act & Assert
        Assert.Throws<CartCheckedOutException>(() => _cart.AddItem(50.0f));
    }

    #endregion

    #region ApplyDiscount Tests

    [Fact]
    public void ApplyDiscount_WithValidPromoCode_ReducesTotalPrice()
    {
        // Arrange
        _cart.AddItem(100.0f);
        var promoCodeConvertor = new PromoCodeConvertorStub("PROMO10", 10.0f, 50.0f);

        // Act
        _cart.ApplyDiscount(promoCodeConvertor);

        // Assert
        Assert.Equal(90.0f, _cart.TotalPrice);
        Assert.True(_cart.DiscountApplied);
    }

    [Fact]
    public void ApplyDiscount_WithTotalPriceBelowMinPrice_ThrowsInvalidPriceException()
    {
        // Arrange
        _cart.AddItem(40.0f);
        var promoCodeConvertor = new PromoCodeConvertorStub("PROMO10", 10.0f, 50.0f);

        // Act & Assert
        Assert.Throws<InvalidPriceException>(() => _cart.ApplyDiscount(promoCodeConvertor));
    }

    [Fact]
    public void ApplyDiscount_WithZeroDiscount_ThrowsInvalidPromoCodeException()
    {
        // Arrange
        _cart.AddItem(100.0f);
        var promoCodeConvertor = new PromoCodeConvertorStub("INVALID", 0.0f, 50.0f);

        // Act & Assert
        Assert.Throws<InvalidPromoCodeException>(() => _cart.ApplyDiscount(promoCodeConvertor));
    }

    [Fact]
    public void ApplyDiscount_WhenDiscountAlreadyApplied_ThrowsDiscountAlreadyAppliedException()
    {
        // Arrange
        _cart.AddItem(100.0f);
        var promoCodeConvertor1 = new PromoCodeConvertorStub("PROMO10", 10.0f, 50.0f);
        var promoCodeConvertor2 = new PromoCodeConvertorStub("PROMO20", 20.0f, 50.0f);
        _cart.ApplyDiscount(promoCodeConvertor1);

        // Act & Assert
        Assert.Throws<DiscountAlreadyAppliedException>(() => _cart.ApplyDiscount(promoCodeConvertor2));
    }

    [Fact]
    public void ApplyDiscount_AfterCheckout_ThrowsCartCheckedOutException()
    {
        // Arrange
        _cart.AddItem(100.0f);
        _cart.Checkout();
        var promoCodeConvertor = new PromoCodeConvertorStub("PROMO10", 10.0f, 50.0f);

        // Act & Assert
        Assert.Throws<CartCheckedOutException>(() => _cart.ApplyDiscount(promoCodeConvertor));
    }

    #endregion

    #region ApplyDiscountWithLogging Tests

    [Fact]
    public void ApplyDiscountWithLogging_WithValidPromoCode_ReducesTotalPriceAndLogs()
    {
        // Arrange
        _cart.AddItem(100.0f);
        var promoCodeConvertor = new PromoCodeConvertorStub("PROMO10", 10.0f, 50.0f);
        var mockLogger = new Mock<ILogger>();

        // Act
        _cart.ApplyDiscountWithLogging(promoCodeConvertor, mockLogger.Object);

        // Assert
        Assert.Equal(90.0f, _cart.TotalPrice);
        Assert.True(_cart.DiscountApplied);
        mockLogger.Verify(l => l.Log(It.Is<string>(s => s.Contains("Promo code converted. Discount: 10%, MinPrice: 50"))), Times.Once);
        mockLogger.Verify(l => l.Log(It.Is<string>(s => s.Contains("Discount applied successfully. Original price: 100, New price: 90"))), Times.Once);
    }

    [Fact]
    public void ApplyDiscountWithLogging_WithTotalPriceBelowMinPrice_LogsAndThrowsException()
    {
        // Arrange
        _cart.AddItem(40.0f);
        var promoCodeConvertor = new PromoCodeConvertorStub("PROMO10", 10.0f, 50.0f);
        var mockLogger = new Mock<ILogger>();

        // Act & Assert
        Assert.Throws<InvalidPriceException>(() => _cart.ApplyDiscountWithLogging(promoCodeConvertor, mockLogger.Object));
        mockLogger.Verify(l => l.Log(It.Is<string>(s => s.Contains("Total price 40 is below minimum price 50"))), Times.Once);
    }

    [Fact]
    public void ApplyDiscountWithLogging_WithZeroDiscount_LogsAndThrowsException()
    {
        // Arrange
        _cart.AddItem(100.0f);
        var promoCodeConvertor = new PromoCodeConvertorStub("INVALID", 0.0f, 50.0f);
        var mockLogger = new Mock<ILogger>();

        // Act & Assert
        Assert.Throws<InvalidPromoCodeException>(() => _cart.ApplyDiscountWithLogging(promoCodeConvertor, mockLogger.Object));
        mockLogger.Verify(l => l.Log(It.Is<string>(s => s.Contains("Invalid promo code: discount is 0"))), Times.Once);
    }

    [Fact]
    public void ApplyDiscountWithLogging_WhenDiscountAlreadyApplied_LogsAndThrowsException()
    {
        // Arrange
        _cart.AddItem(100.0f);
        var promoCodeConvertor1 = new PromoCodeConvertorStub("PROMO10", 10.0f, 50.0f);
        var promoCodeConvertor2 = new PromoCodeConvertorStub("PROMO20", 20.0f, 50.0f);
        var mockLogger = new Mock<ILogger>();
        _cart.ApplyDiscount(promoCodeConvertor1);

        // Act & Assert
        Assert.Throws<DiscountAlreadyAppliedException>(() => _cart.ApplyDiscountWithLogging(promoCodeConvertor2, mockLogger.Object));
        mockLogger.Verify(l => l.Log(It.Is<string>(s => s.Contains("A discount has already been applied to cart"))), Times.Once);
    }

    [Fact]
    public void ApplyDiscountWithLogging_AfterCheckout_LogsAndThrowsException()
    {
        // Arrange
        _cart.AddItem(100.0f);
        _cart.Checkout();
        var promoCodeConvertor = new PromoCodeConvertorStub("PROMO10", 10.0f, 50.0f);
        var mockLogger = new Mock<ILogger>();

        // Act & Assert
        Assert.Throws<CartCheckedOutException>(() => _cart.ApplyDiscountWithLogging(promoCodeConvertor, mockLogger.Object));
        mockLogger.Verify(l => l.Log(It.Is<string>(s => s.Contains("Cart is already checked out"))), Times.Once);
    }

    #endregion

    #region Checkout Tests

    [Fact]
    public void Checkout_WithItems_ResetsCartAndMarksAsCheckedOut()
    {
        // Arrange
        _cart.AddItem(100.0f);
        _cart.AddItem(50.0f);

        // Act
        _cart.Checkout();

        // Assert
        Assert.Equal(0, _cart.TotalPrice);
        Assert.Equal(0, _cart.ItemCount);
        Assert.False(_cart.DiscountApplied);
        Assert.True(_cart.IsCartCheckedOut);
    }

    [Fact]
    public void Checkout_WithDiscountApplied_ResetsDiscountFlag()
    {
        // Arrange
        _cart.AddItem(100.0f);
        var promoCodeConvertor = new PromoCodeConvertorStub("PROMO10", 10.0f, 50.0f);
        _cart.ApplyDiscount(promoCodeConvertor);

        // Act
        _cart.Checkout();

        // Assert
        Assert.False(_cart.DiscountApplied);
    }

    [Fact]
    public void Checkout_WhenAlreadyCheckedOut_ThrowsCartCheckedOutException()
    {
        // Arrange
        _cart.AddItem(100.0f);
        _cart.Checkout();

        // Act & Assert
        Assert.Throws<CartCheckedOutException>(() => _cart.Checkout());
    }

    #endregion

    #region CheckoutWithLogging Tests

    [Fact]
    public void CheckoutWithLogging_WithItems_ResetsCartAndLogs()
    {
        // Arrange
        _cart.AddItem(100.0f);
        _cart.AddItem(50.0f);
        var mockLogger = new Mock<ILogger>();

        // Act
        _cart.CheckoutWithLogging(mockLogger.Object);

        // Assert
        Assert.Equal(0, _cart.TotalPrice);
        Assert.Equal(0, _cart.ItemCount);
        Assert.False(_cart.DiscountApplied);
        Assert.True(_cart.IsCartCheckedOut);
        mockLogger.Verify(l => l.Log(It.Is<string>(s => s.Contains("Checking out cart. Total price: 150, Item count: 2, Discount applied: False"))), Times.Once);
        mockLogger.Verify(l => l.Log(It.Is<string>(s => s.Contains("Checkout completed successfully. Cart has been reset."))), Times.Once);
    }

    [Fact]
    public void CheckoutWithLogging_WhenAlreadyCheckedOut_LogsAndThrowsException()
    {
        // Arrange
        _cart.AddItem(100.0f);
        _cart.Checkout();
        var mockLogger = new Mock<ILogger>();

        // Act & Assert
        Assert.Throws<CartCheckedOutException>(() => _cart.CheckoutWithLogging(mockLogger.Object));
        mockLogger.Verify(l => l.Log(It.Is<string>(s => s.Contains("Cart is already checked out"))), Times.Once);
    }

    #endregion
}