using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForClothes.Shared.ProductDTOs
{
    public class ProductForRestockDTO
    {
        public ProductForRestockDTO() { }

        public ProductForRestockDTO(int productSuppliedID, int id, string name, string brand, int quantityAvailable, decimal price)
        {
            ProductSuppliedId = productSuppliedID;
            Id = id;
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Brand = brand ?? throw new ArgumentNullException(nameof(brand));
            QuantityAvailable = quantityAvailable;
            Price = price;
        }

        public int Id { get; set; }

        public int ProductSuppliedId { get; set; }


        [StringLength(50, ErrorMessage = "El nombre no puede tener más de 50 caracteres.")]
        public string Name { get; set; } = string.Empty;

        [StringLength(50)]
        public string Brand { get; set; } = string.Empty;

        [Range(0, int.MaxValue, ErrorMessage = "La cantidad debe ser igual o mayor que 0.")]
        public int QuantityAvailable { get; set; }

        [DataType(DataType.Currency)]
        [Range(0.01, float.MaxValue, ErrorMessage = "El precio debe ser mayor que 0.")]
        public decimal Price { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is ProductForRestockDTO other &&
                   Id == other.Id &&
                   Name == other.Name &&
                   Brand == other.Brand &&
                   QuantityAvailable == other.QuantityAvailable &&
                   Price == other.Price;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Name, Brand, QuantityAvailable, Price);
        }

    }
}
