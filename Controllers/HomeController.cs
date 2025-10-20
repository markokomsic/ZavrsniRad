using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DigitalCommerce.Data;
using DigitalCommerce.Models;

namespace DigitalCommerce.Controllers
{
	public class HomeController : Controller
	{
		private readonly ApplicationDbContext _context;

		public HomeController(ApplicationDbContext context)
		{
			_context = context;
		}

		public async Task<IActionResult> Index()
		{
			var featuredProduct = await _context.Products
				.FirstOrDefaultAsync(p => p.IsFeatured);

			var products = await _context.Products
				.Where(p => !p.IsFeatured)
				.Take(9)
				.ToListAsync();

			ViewBag.FeaturedProduct = featuredProduct;
			ViewBag.Products = products;

			return View();
		}

		public async Task<IActionResult> Category(string category, string sort = "default")
		{
			
			var productsQuery = _context.Products.Where(p => p.Category == category);
			var products = await productsQuery.ToListAsync();

			products = sort switch
			{
				"price-asc" => products.OrderBy(p => p.Price).ToList(),
				"price-desc" => products.OrderByDescending(p => p.Price).ToList(),
				"name-asc" => products.OrderBy(p => p.Name).ToList(),
				"name-desc" => products.OrderByDescending(p => p.Name).ToList(),
				"brand-asc" => products.OrderBy(p => p.Brand).ToList(),
				_ => products.OrderBy(p => p.Id).ToList() 
			};

			ViewBag.Category = category;
			ViewBag.CurrentSort = sort;

			return View(products);
		}

		public async Task<IActionResult> Details(int id)
		{
			var product = await _context.Products.FindAsync(id);
			if (product == null)
			{
				return NotFound();
			}
			return View(product);
		}

		public IActionResult Error404()
		{
			return View();
		}

		public async Task<IActionResult> Search(string query)
		{
			if (string.IsNullOrWhiteSpace(query))
			{
				return RedirectToAction("Index");
			}

			
			var searchTerm = query.ToLower();
			var products = await _context.Products
				.Where(p =>
					p.Name.ToLower().Contains(searchTerm) ||
					p.Description.ToLower().Contains(searchTerm) ||
					p.Brand.ToLower().Contains(searchTerm) ||
					p.Category.ToLower().Contains(searchTerm))
				.ToListAsync();

			ViewBag.Query = query;
			return View(products);
		}

		[HttpGet]
		public async Task<IActionResult> AutocompleteSearch(string term)
		{
			if (string.IsNullOrWhiteSpace(term))
			{
				return Json(new List<string>());
			}

			var searchTerm = term.ToLower();
			var suggestions = await _context.Products
				.Where(p => p.Name.ToLower().Contains(searchTerm) || p.Brand.ToLower().Contains(searchTerm))
				.Select(p => p.Name)
				.Distinct()
				.Take(5)
				.ToListAsync();

			return Json(suggestions);
		}
		public async Task<IActionResult> AllProducts(string sort = "default")
		{
			
			var products = await _context.Products.ToListAsync();

			
			products = sort switch
			{
				"price-asc" => products.OrderBy(p => p.Price).ToList(),
				"price-desc" => products.OrderByDescending(p => p.Price).ToList(),
				"name-asc" => products.OrderBy(p => p.Name).ToList(),
				"name-desc" => products.OrderByDescending(p => p.Name).ToList(),
				"brand-asc" => products.OrderBy(p => p.Brand).ToList(),
				_ => products.OrderBy(p => p.Id).ToList() 
			};

			ViewBag.Category = "Svi Proizvodi";
			ViewBag.CurrentSort = sort;

			return View("Category", products);
		}
	}
}