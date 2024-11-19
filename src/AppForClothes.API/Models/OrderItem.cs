public class OrderItem
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int OrderId { get; set; }

    [Required]
    public int ProductId { get; set; }

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "must be greater than 0")]
    public int Quantity { get; set; }

    [Required]
    [Display(Name = "Price")]
    [Column(TypeName = "decimal(18, 2)")]
    public decimal UnitPrice { get; set; }

    [Required]
    [Display(Name = "Total Price")]
    [Column(TypeName = "decimal(18, 2)")]
    public decimal TotalPrice
    {
        get
        {
            return UnitPrice * Quantity;
        }
    }

    // Relación con Order
    public Order Order { get; set; }

    // Relación con Product
    public Product Product { get; set; }

    // Constructor sin 'id'
    public OrderItem(int orderId, int productId, int quantity, decimal unitPrice)
    {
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