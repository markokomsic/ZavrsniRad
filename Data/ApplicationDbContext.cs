using Microsoft.EntityFrameworkCore;
using DigitalCommerce.Models;

namespace DigitalCommerce.Data
{
	public class ApplicationDbContext : DbContext
	{
		public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
			: base(options)
		{
		}

		public DbSet<Product> Products { get; set; }
		public DbSet<CartItem> CartItems { get; set; }
		public DbSet<Order> Orders { get; set; }
		public DbSet<OrderItem> OrderItems { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);

			// Seed data - 30+ proizvoda
			modelBuilder.Entity<Product>().HasData(
				// MOBITELI (6 products)
				new Product
				{
					Id = 1,
					Name = "iPhone 16 Pro Max",
					Description = "Najnoviji Apple flagship s A18 Pro čipom, titanium dizajnom i naprednim kamerama",
					Price = 1399.99M,
					OldPrice = 1599.99M,
					Category = "Mobiteli",
					Brand = "Apple",
					ImageUrl = "/images/iphone16promax.jpg",
					IsFeatured = true,
					InStock = true
				},
				new Product
				{
					Id = 2,
					Name = "Google Pixel 9 Pro",
					Description = "Najbolja AI kamera na tržištu s Google Tensor G4 čipom",
					Price = 999.99M,
					Category = "Mobiteli",
					Brand = "Google",
					ImageUrl = "/images/pixel9pro.jpg",
					IsFeatured = false,
					InStock = true
				},
				new Product
				{
					Id = 3,
					Name = "Samsung Galaxy S24 Ultra",
					Description = "Premium Android uređaj s S Pen-om i vrhunskim AMOLED ekranom",
					Price = 1299.99M,
					Category = "Mobiteli",
					Brand = "Samsung",
					ImageUrl = "/images/s24ultra.jpg",
					IsFeatured = false,
					InStock = true
				},
				new Product
				{
					Id = 4,
					Name = "OnePlus 12",
					Description = "Flagship killer s brzim punjenjem i odličnim omjerom cijene i kvalitete",
					Price = 799.99M,
					Category = "Mobiteli",
					Brand = "OnePlus",
					ImageUrl = "/images/oneplus12.jpg",
					IsFeatured = false,
					InStock = true
				},
				new Product
				{
					Id = 5,
					Name = "Xiaomi 14 Pro",
					Description = "Snažan uređaj s Leica kamerama i brzim punjenjem",
					Price = 899.99M,
					Category = "Mobiteli",
					Brand = "Xiaomi",
					ImageUrl = "/images/xiaomi14pro.jpg",
					IsFeatured = false,
					InStock = true
				},
				new Product
				{
					Id = 6,
					Name = "iPhone 15",
					Description = "Prošlogodišnji model po odličnoj cijeni, još uvijek odličan",
					Price = 799.99M,
					Category = "Mobiteli",
					Brand = "Apple",
					ImageUrl = "/images/iphone15.jpg",
					IsFeatured = false,
					InStock = true
				},

				// LAPTOPI (6 products)
				new Product
				{
					Id = 7,
					Name = "MacBook Pro 14\" M4",
					Description = "Najnoviji MacBook s M4 čipom za profesionalce",
					Price = 2199.99M,
					Category = "Laptopi",
					Brand = "Apple",
					ImageUrl = "/images/macbookpro14.jpg",
					IsFeatured = false,
					InStock = true
				},
				new Product
				{
					Id = 8,
					Name = "Dell XPS 15",
					Description = "Premium Windows laptop s InfinityEdge ekranom",
					Price = 1899.99M,
					Category = "Laptopi",
					Brand = "Dell",
					ImageUrl = "/images/dellxps15.jpg",
					IsFeatured = false,
					InStock = true
				},
				new Product
				{
					Id = 9,
					Name = "ASUS ROG Zephyrus G16",
					Description = "Gaming laptop s RTX 4080 grafikom",
					Price = 2499.99M,
					Category = "Laptopi",
					Brand = "ASUS",
					ImageUrl = "/images/rogzephyrus.jpg",
					IsFeatured = false,
					InStock = true
				},
				new Product
				{
					Id = 10,
					Name = "Lenovo ThinkPad X1 Carbon",
					Description = "Poslovni laptop vrhunske kvalitete",
					Price = 1699.99M,
					Category = "Laptopi",
					Brand = "Lenovo",
					ImageUrl = "/images/thinkpadx1.jpg",
					IsFeatured = false,
					InStock = true
				},
				new Product
				{
					Id = 11,
					Name = "HP Spectre x360",
					Description = "Convertible laptop s OLED ekranom",
					Price = 1599.99M,
					Category = "Laptopi",
					Brand = "HP",
					ImageUrl = "/images/spectrex360.jpg",
					IsFeatured = false,
					InStock = true
				},
				new Product
				{
					Id = 12,
					Name = "Microsoft Surface Laptop 6",
					Description = "Elegantni laptop s odličnom tastaturom",
					Price = 1399.99M,
					Category = "Laptopi",
					Brand = "Microsoft",
					ImageUrl = "/images/surfacelaptop6.jpg",
					IsFeatured = false,
					InStock = true
				},

				// SLUŠALICE (6 products)
				new Product
				{
					Id = 13,
					Name = "AirPods Pro 2",
					Description = "Premium bežične slušalice s aktivnim poništavanjem buke",
					Price = 279.99M,
					Category = "Slušalice",
					Brand = "Apple",
					ImageUrl = "/images/airpodspro2.jpg",
					IsFeatured = false,
					InStock = true
				},
				new Product
				{
					Id = 14,
					Name = "Sony WH-1000XM5",
					Description = "Najbolje over-ear slušalice za poništavanje buke",
					Price = 399.99M,
					Category = "Slušalice",
					Brand = "Sony",
					ImageUrl = "/images/sonywh1000xm5.jpg",
					IsFeatured = false,
					InStock = true
				},
				new Product
				{
					Id = 15,
					Name = "Bose QuietComfort Ultra",
					Description = "Vrhunski zvuk i udobnost za dugo nošenje",
					Price = 429.99M,
					Category = "Slušalice",
					Brand = "Bose",
					ImageUrl = "/images/boseqc.jpg",
					IsFeatured = false,
					InStock = true
				},
				new Product
				{
					Id = 16,
					Name = "Samsung Galaxy Buds3 Pro",
					Description = "Premijum earbuds s odličnom integracijom sa Samsung uređajima",
					Price = 249.99M,
					Category = "Slušalice",
					Brand = "Samsung",
					ImageUrl = "/images/galaxybuds3.jpg",
					IsFeatured = false,
					InStock = true
				},
				new Product
				{
					Id = 17,
					Name = "Jabra Elite 10",
					Description = "Ergonomski dizajn s kristalno čistim zvukom",
					Price = 279.99M,
					Category = "Slušalice",
					Brand = "Jabra",
					ImageUrl = "/images/jabraelite10.jpg",
					IsFeatured = false,
					InStock = true
				},
				new Product
				{
					Id = 18,
					Name = "Sennheiser Momentum 4",
					Description = "Audiofilski zvuk s do 60 sati trajanja baterije",
					Price = 379.99M,
					Category = "Slušalice",
					Brand = "Sennheiser",
					ImageUrl = "/images/sennheisermomentum4.jpg",
					IsFeatured = false,
					InStock = true
				},

				// PAMETNI SATOVI (6 products)
				new Product
				{
					Id = 19,
					Name = "Apple Watch Series 10",
					Description = "Najnoviji Apple Watch s većim ekranom i bržim punjenjem",
					Price = 449.99M,
					Category = "Pametni Satovi",
					Brand = "Apple",
					ImageUrl = "/images/applewatch10.jpg",
					IsFeatured = false,
					InStock = true
				},
				new Product
				{
					Id = 20,
					Name = "Samsung Galaxy Watch 7",
					Description = "Premium Android smartwatch s health tracking-om",
					Price = 349.99M,
					Category = "Pametni Satovi",
					Brand = "Samsung",
					ImageUrl = "/images/galaxywatch7.jpg",
					IsFeatured = false,
					InStock = true
				},
				new Product
				{
					Id = 21,
					Name = "Garmin Fenix 7",
					Description = "Rugged outdoor smartwatch za sportaše",
					Price = 699.99M,
					Category = "Pametni Satovi",
					Brand = "Garmin",
					ImageUrl = "/images/garminfenix7.jpg",
					IsFeatured = false,
					InStock = true
				},
				new Product
				{
					Id = 22,
					Name = "Google Pixel Watch 3",
					Description = "Elegantan dizajn s Fitbit integracijom",
					Price = 399.99M,
					Category = "Pametni Satovi",
					Brand = "Google",
					ImageUrl = "/images/pixelwatch3.jpg",
					IsFeatured = false,
					InStock = true
				},
				new Product
				{
					Id = 23,
					Name = "Fitbit Sense 3",
					Description = "Health-focused smartwatch s EDA senzorom",
					Price = 299.99M,
					Category = "Pametni Satovi",
					Brand = "Fitbit",
					ImageUrl = "/images/fitbitsense3.jpg",
					IsFeatured = false,
					InStock = true
				},
				new Product
				{
					Id = 24,
					Name = "Huawei Watch GT 4",
					Description = "Sat s dugim trajanjem baterije do 14 dana",
					Price = 279.99M,
					Category = "Pametni Satovi",
					Brand = "Huawei",
					ImageUrl = "/images/huaweiwatchgt4.jpg",
					IsFeatured = false,
					InStock = true
				},

				// TIPKOVNICE (4 products)
				new Product
				{
					Id = 25,
					Name = "Logitech MX Keys S",
					Description = "Premium bežična tipkovnica za produktivnost",
					Price = 119.99M,
					Category = "Tipkovnice",
					Brand = "Logitech",
					ImageUrl = "/images/mxkeyss.jpg",
					IsFeatured = false,
					InStock = true
				},
				new Product
				{
					Id = 26,
					Name = "Corsair K70 RGB Pro",
					Description = "Mehanička gaming tipkovnica s Cherry MX switchevima",
					Price = 179.99M,
					Category = "Tipkovnice",
					Brand = "Corsair",
					ImageUrl = "/images/corsairk70.jpg",
					IsFeatured = false,
					InStock = true
				},
				new Product
				{
					Id = 27,
					Name = "Keychron K8 Pro",
					Description = "Hot-swappable mehanička tipkovnica",
					Price = 109.99M,
					Category = "Tipkovnice",
					Brand = "Keychron",
					ImageUrl = "/images/keychronk8.jpg",
					IsFeatured = false,
					InStock = true
				},
				new Product
				{
					Id = 28,
					Name = "Razer BlackWidow V4 Pro",
					Description = "Full-featured gaming tipkovnica s command dial-om",
					Price = 229.99M,
					Category = "Tipkovnice",
					Brand = "Razer",
					ImageUrl = "/images/razerblackwidow.jpg",
					IsFeatured = false,
					InStock = true
				},

				// MIŠEVI (4 products)
				new Product
				{
					Id = 29,
					Name = "Logitech MX Master 3S",
					Description = "Najbolji ergonomski miš za produktivnost",
					Price = 99.99M,
					Category = "Miševi",
					Brand = "Logitech",
					ImageUrl = "/images/mxmaster3s.jpg",
					IsFeatured = false,
					InStock = true
				},
				new Product
				{
					Id = 30,
					Name = "Razer DeathAdder V3 Pro",
					Description = "Lagani bežični gaming miš s Focus Pro senzorom",
					Price = 149.99M,
					Category = "Miševi",
					Brand = "Razer",
					ImageUrl = "/images/deathadderv3.jpg",
					IsFeatured = false,
					InStock = true
				},
				new Product
				{
					Id = 31,
					Name = "Logitech G Pro X Superlight 2",
					Description = "Ultra-lagani esports miš (60g)",
					Price = 159.99M,
					Category = "Miševi",
					Brand = "Logitech",
					ImageUrl = "/images/gprosuperlight2.jpg",
					IsFeatured = false,
					InStock = true
				},
				new Product
				{
					Id = 32,
					Name = "SteelSeries Aerox 5",
					Description = "Lagani gaming miš s 9 programabilnim tipkama",
					Price = 89.99M,
					Category = "Miševi",
					Brand = "SteelSeries",
					ImageUrl = "/images/aerox5.jpg",
					IsFeatured = false,
					InStock = true
				}
			);

			// Decimal precision
			modelBuilder.Entity<Product>()
				.Property(p => p.Price)
				.HasPrecision(18, 2);

			modelBuilder.Entity<CartItem>()
				.Property(c => c.Price)
				.HasPrecision(18, 2);

			modelBuilder.Entity<Order>()
				.Property(o => o.TotalAmount)
				.HasPrecision(18, 2);

			modelBuilder.Entity<OrderItem>()
				.Property(oi => oi.Price)
				.HasPrecision(18, 2);

			modelBuilder.Entity<Product>()
				.Property(p => p.OldPrice)
				.HasPrecision(18, 2);

		}
	}
}