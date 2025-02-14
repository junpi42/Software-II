using AppForClothes.Web.API;
using System.ComponentModel.DataAnnotations;
using System.Drawing.Text;
using System.Text.Json.Serialization;
using System.Xml.Linq;

namespace AppForClothes.Web
{
    public class OrderStateContainer
    {
        public int OrderIdDetail { get; set; }
        public OrderForCreateDTO Rental { get; private set; } = new OrderForCreateDTO()
        {
            OrderItems = new List<OrderItemDTO>()
        };

        // Diccionario para almacenar el stock disponible de cada producto
        public Dictionary<int, int> ProductStocks { get; private set; } = new Dictionary<int, int>();

        public event Action? OnChange;

        private void NotifyStateChanged() => OnChange?.Invoke();

        public void AddMovieToRental(ProductForPurchaseDTO product)
        {
            // Al agregar un producto, almacenamos su stock (si aún no se ha guardado)
            if (!ProductStocks.ContainsKey(product.Id))
            {
                ProductStocks[product.Id] = product.Stock;
            }

            var existingItem = Rental.OrderItems.FirstOrDefault(ri => ri.ProductID == product.Id);

            if (existingItem != null)
            {
                existingItem.Quantity = 1; // Reiniciamos a 1 (o podrías incrementarlo si lo prefieres)
            }
            else
            {
                Rental.OrderItems.Add(new OrderItemDTO()
                {
                    ProductID = product.Id,
                    Name = product.Name,
                    PriceForPurchase = product.PriceForPurchase,
                    Type = product.CategoryName,
                    Quantity = 1,
                    Size = product.Size,
                });
            }

            ComputeTotalPrice(); // Recalcular el precio total
            NotifyStateChanged();
        }

        private void ComputeTotalPrice()
        {
            Rental.TotalPrice = Rental.OrderItems.Sum(ri => ri.PriceForPurchase * ri.Quantity);
        }

        public void RemoveRentalItemToRent(OrderItemDTO item)
        {
            Rental.OrderItems.Remove(item);
            ComputeTotalPrice();
        }

        public void ClearRentingCart()
        {
            Rental.OrderItems.Clear();
            Rental.TotalPrice = 0;
        }
        public void RentalProcessed()
        {
            // Reiniciamos el carrito
            Rental = new OrderForCreateDTO()
            {
                OrderItems = new List<OrderItemDTO>()
            };
        }

        public void UpdateItemQuantity(int productId, int newQuantity)
        {
            var item = Rental.OrderItems.FirstOrDefault(ri => ri.ProductID == productId);

            if (item != null)
            {
                if (newQuantity > 0)
                {
                    item.Quantity = newQuantity;
                }
                else
                {
                    Rental.OrderItems.Remove(item);
                }

                ComputeTotalPrice();
                NotifyStateChanged();
            }
        }
    }
}
