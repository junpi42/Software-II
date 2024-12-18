using AppForClothes.Shared.OrderDTOs;
using AppForClothes.Shared.ProductDTOs;


public class OrderState
{
    public OrderForCreateDTO Order { get; private set; } = new OrderForCreateDTO()
    {
        OrderItems = new List<OrderItemDTO>()
    };
    private void NotifyStateChanged()
    {
        try
        {
            OnChange?.Invoke();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al notificar el cambio de estado: {ex.Message}");
        }
    }

    public event Action? OnChange;

    

    public decimal ComputeTotalPrice()
    {
        return Order.TotalPrice; 
    }

    private void RecalculateTotalPrice()
    {
        decimal total = Order.OrderItems.Sum(item => item.PriceForPurchase * item.Quantity);
        Order.TotalPrice = total;
    }


    public void AddItemToOrder(ProductForPurchaseDTO product)
    {
        var existingItem = Order.OrderItems.FirstOrDefault(oi => oi.ProductID == product.Id);

        if (existingItem != null)
        {
            existingItem.Quantity=1;
        }
        else
        {
            Order.OrderItems.Add(new OrderItemDTO(
                productID: product.Id,
                name: product.Name,
                priceForPurchase: product.PriceForPurchase,
                type: product.CategoryName,
                size: product.Size,
                quantity: 1
            ));
        }

        RecalculateTotalPrice();
        NotifyStateChanged();
    }
    public void UpdateQuantity(OrderItemDTO product,int newQuantity)
    {
        
        
        product.Quantity = newQuantity;

        RecalculateTotalPrice();
        NotifyStateChanged();
    }


    public void RemoveItemFromOrder(OrderItemDTO item)
    {
        if (item != null)
        {
            Order.OrderItems.Remove(item);
            RecalculateTotalPrice();
            NotifyStateChanged();
        }
    }

    public void ClearOrderCart()
    {
        Order.OrderItems.Clear();
        RecalculateTotalPrice();
        NotifyStateChanged();
    }
}
