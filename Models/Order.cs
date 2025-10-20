namespace DigitalCommerce.Models
{
	public class Order
	{
		public int Id { get; set; }
		public string OrderNumber { get; set; } = string.Empty;
		public DateTime OrderDate { get; set; }
		public decimal TotalAmount { get; set; }

		// Customer Info
		public string CustomerName { get; set; } = string.Empty;
		public string Email { get; set; } = string.Empty;
		public string Phone { get; set; } = string.Empty;

		// Shipping Info
		public string Address { get; set; } = string.Empty;
		public string City { get; set; } = string.Empty;
		public string PostalCode { get; set; } = string.Empty;
		public string Country { get; set; } = string.Empty;

		// Payment Info 
		public string CardType { get; set; } = string.Empty;
		public string LastFourDigits { get; set; } = string.Empty;

		public List<OrderItem> OrderItems { get; set; } = new();
	}

	public class OrderItem
	{
		public int Id { get; set; }
		public int OrderId { get; set; }
		public int ProductId { get; set; }
		public string ProductName { get; set; } = string.Empty;
		public decimal Price { get; set; }
		public int Quantity { get; set; }
	}
}