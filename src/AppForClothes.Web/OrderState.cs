
using AppForClothes.Web.API;
using AppForClothes.Shared.OrderDTOs;
using AppForClothes.Shared.ProductDTOs;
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


        public void AddMovieToRental(ProductForPurchaseDTO movie)
        {
            if (!Rental.OrderItems.Any(ri => ri.ProductID == movie.Id))
                Rental.OrderItems.Add(new OrderItemDTO()
                {
                    ProductID = movie.Id,
                    Name = movie.Name,
                    PriceForPurchase = movie.PriceForPurchase,
                    Type = movie.CategoryName,
                    Quantity = 1,
                    Size = movie.Size,
                }
            );
            ComputeTotalPrice();
        }
        private void ComputeTotalPrice()
        {

            Rental.TotalPrice = Rental.OrderItems.Sum(ri => ri.TotalPrice);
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