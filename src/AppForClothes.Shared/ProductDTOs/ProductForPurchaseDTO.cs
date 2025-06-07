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
        public ProductForPurchaseDTO(int id, string name,string categoryName,string gender,decimal priceForPurchase, int quantityForPurchase)
        {
            Id = id;
            Name = name ?? throw new ArgumentNullException(nameof(name));
            CategoryName = categoryName;
            Gender = gender;
            PriceForPurchase = priceForPurchase;
            QuantityForPurchase = quantityForPurchase;
            


        }
        public ProductForPurchaseDTO(int id, string name, string categoryName, string gender, decimal priceForPurchase, int quantityForPurchase,string size,int stock): this(id,name,categoryName,gender,priceForPurchase,quantityForPurchase) 
        {

            Size = size;
            Stock = stock;


        }

        // Propiedades del DTO

        public int Id { get; set; }

        public int Stock { get; set; }

        [StringLength(50, ErrorMessage = "El nombre no puede tener más de 50 caracteres.")]
        public string Name { get; set; } = string.Empty;

        public string CategoryName  {  get; set; }

        public string Gender { get; set; }


        [DataType(DataType.Currency)]
        [Range(1, float.MaxValue, ErrorMessage = "Minimum price is 1 ")]
        [Display(Name = "Price For Purchase")]
        [Precision(10, 2)]
        public decimal PriceForPurchase { get; set; }


        [Display(Name = "Quantity For Purchase")]
        [Range(1, int.MaxValue, ErrorMessage = "Minimum quantity for Purchase is 1")]
        public int QuantityForPurchase { get; set; }


        
        public string Size { get; set; }


        // Sobrescribir Equals para comparar objetos (opcional)

        public override bool Equals(object? obj)
        {
            if (obj is not ProductForPurchaseDTO other) return false;
            return Id == other.Id &&
                   Name == other.Name &&
                   CategoryName == other.CategoryName &&
                   Gender == other.Gender &&
                   PriceForPurchase == other.PriceForPurchase &&
                   QuantityForPurchase == other.QuantityForPurchase;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Name, CategoryName, Gender, PriceForPurchase, QuantityForPurchase);
        }

    }
}
