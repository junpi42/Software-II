using System;
using System.ComponentModel.DataAnnotations;

namespace AppForClothes.Shared.ProductDTOs
{
    public class ProductForPurchaseDTO
    {
        // Constructor vacío
        public ProductForPurchaseDTO()
        {
        }

        // Constructor con inicialización automática
        public ProductForPurchaseDTO(int id, string name, decimal sellPrice, string gender, string size, string type, int stock)
        {
            Id = id;

            // Validación de valores nulos
            Name = name ?? throw new ArgumentNullException(nameof(name));
            SellPrice = sellPrice;

            // Inicialización y validación
            Gender = gender ?? throw new ArgumentNullException(nameof(gender));
            Size = size ?? throw new ArgumentNullException(nameof(size));
            Type = type ?? throw new ArgumentNullException(nameof(type));
            Stock = stock >= 0 ? stock : throw new ArgumentOutOfRangeException(nameof(stock), "El stock no puede ser negativo.");
        }

        // Propiedades del DTO

        public int Id { get; set; }

        [StringLength(50, ErrorMessage = "El nombre no puede tener más de 50 caracteres.")]
        public string Name { get; set; } = string.Empty;

        [DataType(DataType.Currency)]
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio de venta debe ser mayor a 0.")]
        [Display(Name = "Precio de Venta")]
        public decimal SellPrice { get; set; }

        [Required(ErrorMessage = "El género es obligatorio.")]
        [StringLength(20, ErrorMessage = "El género no puede tener más de 20 caracteres.")]
        public string Gender { get; set; } = string.Empty;

        [Required(ErrorMessage = "La talla es obligatoria.")]
        [StringLength(10, ErrorMessage = "La talla no puede tener más de 10 caracteres.")]
        public string Size { get; set; } = string.Empty;

        [Required(ErrorMessage = "El tipo es obligatorio.")]
        [StringLength(30, ErrorMessage = "El tipo no puede tener más de 30 caracteres.")]
        public string Type { get; set; } = string.Empty;

        [Range(0, int.MaxValue, ErrorMessage = "El stock debe ser mayor o igual a 0.")]
        public int Stock { get; set; }

        // Sobrescribir Equals para comparar objetos (opcional)
        public override bool Equals(object? obj)
        {
            return obj is ProductForPurchaseDTO dto &&
                   Id == dto.Id &&
                   Name == dto.Name &&
                   SellPrice == dto.SellPrice &&
                   Gender == dto.Gender &&
                   Size == dto.Size &&
                   Type == dto.Type &&
                   Stock == dto.Stock;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Name, SellPrice, Gender, Size, Type, Stock);
        }
    }
}
