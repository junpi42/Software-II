using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppForClothes.API.Models
{
    [PrimaryKey(nameof(ProductId), nameof(OrderId))]
	public class OrderItem
	{
		public OrderItem() { }

		public OrderItem(Product product,int quantity,Order order) 
		{
			Product = product;
			Quantity= quantity;
			ProductId = product.Id;
			Order = order;
			OrderId= order.Id;
			Price = product.Id;
		}
	    public Product Product { get; set; }
	    public int ProductId { get; set; }
		public Order Order { get; set; }
		public int OrderId { get; set; }

        [Precision(10, 2)]
        public decimal Price { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "You must provide a quantity higher than 1")]
		public int Quantity { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is OrderItem item &&
                   EqualityComparer<Product>.Default.Equals(Product, item.Product) &&
                   ProductId == item.ProductId &&
                   OrderId == item.OrderId &&

                   //we don't check Purchase because we could end in an infinite loop

                   Quantity == item.Quantity &&
                   Price == item.Price;

		public Order Order
		{
			get => default;
			set
			{
			}
		}

        public override int GetHashCode()
			{
            return HashCode.Combine(OrderId, OrderId);
		}

		public OrderItem() { }


		public OrderItem(int id, int orderId, int productId, int quantity, decimal unitPrice)
		{
			Id = id;
			OrderId = orderId;
			ProductId = productId;
			Quantity = quantity;
			UnitPrice = unitPrice;
		}


		public override bool Equals(object? obj)
		{
			return obj is OrderItem orderItem &&
				   Id == orderItem.Id;
		}


	}
}