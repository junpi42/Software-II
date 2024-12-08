using Microsoft.EntityFrameworkCore;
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
        public ProductForPurchaseDTO(int id, string name, string type, decimal priceForPurchase, int quantityForPurchase)
        {
            Id = id;
            Name = name ?? throw new ArgumentNullException(nameof(name));
            PriceForPurchase = priceForPurchase;
            Type = type ?? throw new ArgumentNullException(nameof(type));
            QuantityForPurchase= quantityForPurchase;
           
        }
        

        // Propiedades del DTO

        public int Id { get; set; }

        [StringLength(50, ErrorMessage = "El nombre no puede tener más de 50 caracteres.")]
        public string Name { get; set; } = string.Empty;

        public string Type {  get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        [Display(Name = "Release Date")]
        public DateTime ReleaseDate { get; set; }
        [DataType(DataType.Currency)]
        [Range(1, float.MaxValue, ErrorMessage = "Minimum price is 1 ")]
        [Display(Name = "Price For Purchase")]
        [Precision(10, 2)]
        public decimal PriceForPurchase { get; set; }

        [Display(Name = "Quantity For Purchase")]
        [Range(1, int.MaxValue, ErrorMessage = "Minimum quantity for Purchase is 1")]
        public int QuantityForPurchase { get; set; }

        [Display(Name = "Number of Purchase Items")]
        public int NumberOfPurchaseItems { get; set; }


        // Sobrescribir Equals para comparar objetos (opcional)
        
       public override bool Equals(object? obj)
        {
            return obj is ProductForPurchaseDTO dTO &&
                   Id == dTO.Id &&
                   Name == dTO.Name &&
                   PriceForPurchase == dTO.PriceForPurchase &&
                   Type == dTO.Type &&
                   QuantityForPurchase == dTO.QuantityForPurchase;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Name);
        }
    }
}
