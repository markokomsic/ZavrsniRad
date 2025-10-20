using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DigitalCommerce.Data;
using DigitalCommerce.Models;


namespace DigitalCommerce.Controllers
{
	public class CartController : Controller
	{
		private readonly ApplicationDbContext _context;

		public CartController(ApplicationDbContext context)
		{
			_context = context;
		}

		private string GetCartSessionId()
		{
			var sessionId = HttpContext.Session.GetString("CartSessionId");
			if (string.IsNullOrEmpty(sessionId))
			{
				sessionId = Guid.NewGuid().ToString();
				HttpContext.Session.SetString("CartSessionId", sessionId);
			}
			return sessionId;
		}

		public async Task<IActionResult> Index()
		{
			var sessionId = GetCartSessionId();
			var cartItems = await _context.CartItems
				.Where(c => c.SessionId == sessionId)
				.ToListAsync();

			return View(cartItems);
		}

		[HttpPost]
		public async Task<IActionResult> AddToCart(int productId, string returnUrl = null)
		{
			var product = await _context.Products.FindAsync(productId);
			if (product == null)
			{
				return NotFound();
			}

			var sessionId = GetCartSessionId();

			var existingCartItem = await _context.CartItems
				.FirstOrDefaultAsync(c => c.ProductId == productId && c.SessionId == sessionId);

			if (existingCartItem != null)
			{
				existingCartItem.Quantity++;
				_context.Update(existingCartItem);
			}
			else
			{
				var cartItem = new CartItem
				{
					ProductId = product.Id,
					ProductName = product.Name,
					Price = product.Price,
					Quantity = 1,
					ImageUrl = product.ImageUrl,
					SessionId = sessionId
				};
				_context.CartItems.Add(cartItem);
			}

			await _context.SaveChangesAsync();

			TempData["ToastMessage"] = $"{product.Name} je dodan u košaricu!";
			TempData["ToastType"] = "success";

			
			if (!string.IsNullOrEmpty(returnUrl))
			{
				return Redirect(returnUrl);
			}

			
			var referer = Request.Headers["Referer"].ToString();
			if (!string.IsNullOrEmpty(referer))
			{
				return Redirect(referer);
			}

			
			return RedirectToAction("Index", "Home");
		}

		[HttpPost]
		public async Task<IActionResult> UpdateQuantity(int id, int quantity)
		{
			var cartItem = await _context.CartItems.FindAsync(id);
			if (cartItem == null)
			{
				return NotFound();
			}

			if (quantity <= 0)
			{
				_context.CartItems.Remove(cartItem);
			}
			else
			{
				cartItem.Quantity = quantity;
				_context.Update(cartItem);
			}

			await _context.SaveChangesAsync();
			return RedirectToAction("Index");
		}

		[HttpPost]
		public async Task<IActionResult> RemoveFromCart(int id)
		{
			var cartItem = await _context.CartItems.FindAsync(id);
			if (cartItem != null)
			{
				_context.CartItems.Remove(cartItem);
				await _context.SaveChangesAsync();
			}

			return RedirectToAction("Index");
		}

		public async Task<IActionResult> GetCartCount()
		{
			var sessionId = GetCartSessionId();
			var count = await _context.CartItems
				.Where(c => c.SessionId == sessionId)
				.SumAsync(c => c.Quantity);

			return Json(new { count });
		}
	}
}