using AppForClothes.Web.API;
namespace AppForClothes.Web
{
    public class RestockStateContainer
    {
        public int RestockIdDetail { get; set; }

        public RestockForCreateDTO Rental { get; private set; } = new RestockForCreateDTO()
        {
            Items = new List<RestockItemDTO>()
        };

        // Diccionario para mantener el stock actual de productos
        public Dictionary<int, int> ProductStocks { get; private set; } = new Dictionary<int, int>();

        public event Func<Task>? OnChange;

        private async void NotifyStateChanged()
        {
            if (OnChange is not null)
            {
                await OnChange.Invoke();
            }
        }




        public void AddProductToRestock(ProductForRestockDTO product)
        {
            if (!ProductStocks.ContainsKey(product.Id))
            {
                ProductStocks[product.Id] = product.QuantityAvailable;
            }

            var existingItem = Rental.Items.FirstOrDefault(item => item.ProductSuppliedId == product.ProductSuppliedId);
            Console.WriteLine($"Adding product: {product.Name} (ProductSuppliedId = {product.ProductSuppliedId})");


            if (existingItem != null)
            {
                existingItem.Quantity += 1;
            }
            else
            {
                Rental.Items.Add(new RestockItemDTO
                {
                    ProductSuppliedId = product.ProductSuppliedId,
                    Name = product.Name,
                    Brand = product.Brand,
                    Size = "M",
                    Quantity = 1,
                    Price = product.Price
                });
            }
            ComputeTotalPrice();
            NotifyStateChanged();
        }

        public void RemoveRestockItemToRestock(RestockItemDTO item)
        {
            Rental.Items.Remove(item);
            NotifyStateChanged();
        }

        private void ComputeTotalPrice()
        {
            Rental.TotalPrice = Rental.Items.Sum(ri => ri.Price * ri.Quantity);
        }

        public void UpdateItemQuantity(int productId, int newQuantity)
        {
            var item = Rental.Items.FirstOrDefault(i => i.ProductSuppliedId == productId);

            if (item != null)
            {
                if (newQuantity > 0)
                {
                    item.Quantity = newQuantity;
                }
                else
                {
                    Rental.Items.Remove(item);
                }
                ComputeTotalPrice();
                NotifyStateChanged();
            }
        }

        public void ClearRestockCart()
        {
            Rental.Items.Clear();
            NotifyStateChanged();
        }

        public void RestockProcessed()
        {
            Rental = new RestockForCreateDTO()
            {
                Items = new List<RestockItemDTO>()
            };
            NotifyStateChanged();
        }
    }
}
