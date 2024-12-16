using AppForClothes.Shared.OrderDTOs;
using AppForClothes.Shared.ProductDTOs;

namespace AppForClothes.Web.Components.Pages.Orders
{
    public class OrderState
    {
        // Estado de la orden actual
        public OrderForCreateDTO Order { get; private set; } = new OrderForCreateDTO()
        {
            OrderItems = new List<OrderItemDTO>()
        };

        
        public event Action? OnChange;

        // Método para calcular el precio total
        public decimal ComputeTotalPrice()
        {
            return Order.TotalPrice;
        }


        private void NotifyStateChanged() => OnChange?.Invoke();

        // Añadir un producto al pedido
        public void AddItemToOrder(ProductForPurchaseDTO product)
        {
            // Verificar si el producto ya esta
            if (!Order.OrderItems.Any(oi => oi.ProductID == product.Id))
            {
                // Agregar un nuevo OrderItemDTO
                Order.OrderItems.Add(new OrderItemDTO(
                    productID: product.Id,
                    name: product.Name,
                    priceForPurchase: product.PriceForPurchase,
                    type: product.CategoryName,
                    quantity: 1 
                ));

                ComputeTotalPrice();
            }
        }

        // Método para eliminar un producto del pedido
        public void RemoveItemFromOrder(OrderItemDTO item)
        {
            
            if (item != null)
            {
                Order.OrderItems.Remove(item);
                ComputeTotalPrice();
                
            }
        }


        

        public void ClearOrderCart()
        {
            Order.OrderItems.Clear();
            ComputeTotalPrice() ;
            
        }

        public void OrderProcessed()
        {
            //we have finished the rental process so we create a new object without data
            Order = new OrderForCreateDTO()
            {
                OrderItems = new List<OrderItemDTO>()
            };
        }

    }
}
