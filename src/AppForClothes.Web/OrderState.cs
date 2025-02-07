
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

        public event Action? OnChange;

        private void NotifyStateChanged() => OnChange?.Invoke();


        public void AddMovieToRental(ProductForPurchaseDTO product)
        {
            var existingItem = Rental.OrderItems.FirstOrDefault(ri => ri.ProductID == product.Id);

            if (existingItem != null)
            {
                existingItem.Quantity++; // Incrementamos la cantidad si ya está en la lista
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
            //we have finished the rental process so we create a new object without data
            Rental = new OrderForCreateDTO()
            {
                OrderItems = new List<OrderItemDTO>()
            };
        }
    }
}