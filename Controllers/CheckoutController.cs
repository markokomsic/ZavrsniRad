using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DigitalCommerce.Data;
using DigitalCommerce.Models;

namespace DigitalCommerce.Controllers
{
	public class CheckoutController : Controller
	{
		private readonly ApplicationDbContext _context;

		public CheckoutController(ApplicationDbContext context)
		{
			_context = context;
		}

		private string GetCartSessionId()
		{
			return HttpContext.Session.GetString("CartSessionId") ?? string.Empty;
		}

		public async Task<IActionResult> Index()
		{
			var sessionId = GetCartSessionId();
			var cartItems = await _context.CartItems
				.Where(c => c.SessionId == sessionId)
				.ToListAsync();

			if (!cartItems.Any())
			{
				return RedirectToAction("Index", "Cart");
			}

			ViewBag.CartItems = cartItems;
			ViewBag.TotalAmount = cartItems.Sum(c => c.Price * c.Quantity);

			return View(new Order());
		}

		[HttpPost]
		public async Task<IActionResult> PlaceOrder(Order order)
		{
			var sessionId = GetCartSessionId();
			var cartItems = await _context.CartItems
				.Where(c => c.SessionId == sessionId)
				.ToListAsync();

			if (!cartItems.Any())
			{
				return RedirectToAction("Index", "Cart");
			}

			order.OrderNumber = "TC" + DateTime.Now.Ticks.ToString().Substring(8);
			order.OrderDate = DateTime.Now;
			order.TotalAmount = cartItems.Sum(c => c.Price * c.Quantity);

			foreach (var cartItem in cartItems)
			{
				order.OrderItems.Add(new OrderItem
				{
					ProductId = cartItem.ProductId,
					ProductName = cartItem.ProductName,
					Price = cartItem.Price,
					Quantity = cartItem.Quantity
				});
			}

			_context.Orders.Add(order);
			_context.CartItems.RemoveRange(cartItems);
			await _context.SaveChangesAsync();

			return RedirectToAction("Confirmation", new { orderNumber = order.OrderNumber });
		}

		public async Task<IActionResult> Confirmation(string orderNumber)
		{
			var order = await _context.Orders
				.Include(o => o.OrderItems)
				.FirstOrDefaultAsync(o => o.OrderNumber == orderNumber);

			if (order == null)
			{
				return NotFound();
			}

			return View(order);
		}
	}
}