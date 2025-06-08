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

        public event Action? OnChange;

        private void NotifyStateChanged() => OnChange?.Invoke();

        public void AddProductToRestock(ProductForRestockDTO product)
        {
            if (!ProductStocks.ContainsKey(product.Id))
            {
                ProductStocks[product.Id] = product.QuantityAvailable;
            }

            var existingItem = Rental.Items.FirstOrDefault(item => item.ProductSuppliedId == product.Id);

            if (existingItem != null)
            {
                existingItem.Quantity += 1; // ✅ Se incrementa la cantidad si ya está
            }
            else
            {
                Rental.Items.Add(new RestockItemDTO
                {
                    ProductSuppliedId = product.Id,
                    Name = product.Name,
                    Brand = product.Brand,
                    Size = "M", // Valor por defecto si no viene del DTO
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
