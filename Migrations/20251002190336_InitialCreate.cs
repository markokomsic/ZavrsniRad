using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DigitalCommerce.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CartItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ProductId = table.Column<int>(type: "INTEGER", nullable: false),
                    ProductName = table.Column<string>(type: "TEXT", nullable: false),
                    Price = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false),
                    ImageUrl = table.Column<string>(type: "TEXT", nullable: false),
                    SessionId = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CartItems", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    OrderNumber = table.Column<string>(type: "TEXT", nullable: false),
                    OrderDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    CustomerName = table.Column<string>(type: "TEXT", nullable: false),
                    Email = table.Column<string>(type: "TEXT", nullable: false),
                    Phone = table.Column<string>(type: "TEXT", nullable: false),
                    Address = table.Column<string>(type: "TEXT", nullable: false),
                    City = table.Column<string>(type: "TEXT", nullable: false),
                    PostalCode = table.Column<string>(type: "TEXT", nullable: false),
                    Country = table.Column<string>(type: "TEXT", nullable: false),
                    CardType = table.Column<string>(type: "TEXT", nullable: false),
                    LastFourDigits = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    Price = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    Category = table.Column<string>(type: "TEXT", nullable: false),
                    ImageUrl = table.Column<string>(type: "TEXT", nullable: false),
                    IsFeatured = table.Column<bool>(type: "INTEGER", nullable: false),
                    Brand = table.Column<string>(type: "TEXT", nullable: false),
                    InStock = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OrderItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    OrderId = table.Column<int>(type: "INTEGER", nullable: false),
                    ProductId = table.Column<int>(type: "INTEGER", nullable: false),
                    ProductName = table.Column<string>(type: "TEXT", nullable: false),
                    Price = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderItems_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Brand", "Category", "Description", "ImageUrl", "InStock", "IsFeatured", "Name", "Price" },
                values: new object[,]
                {
                    { 1, "Apple", "Mobiteli", "Najnoviji Apple flagship s A18 Pro čipom, titanium dizajnom i naprednim kamerama", "/images/iphone16promax.jpg", true, true, "iPhone 16 Pro Max", 1399.99m },
                    { 2, "Google", "Mobiteli", "Najbolja AI kamera na tržištu s Google Tensor G4 čipom", "/images/pixel9pro.jpg", true, false, "Google Pixel 9 Pro", 999.99m },
                    { 3, "Samsung", "Mobiteli", "Premium Android uređaj s S Pen-om i vrhunskim AMOLED ekranom", "/images/s24ultra.jpg", true, false, "Samsung Galaxy S24 Ultra", 1299.99m },
                    { 4, "OnePlus", "Mobiteli", "Flagship killer s brzim punjenjem i odličnim omjerom cijene i kvalitete", "/images/oneplus12.jpg", true, false, "OnePlus 12", 799.99m },
                    { 5, "Xiaomi", "Mobiteli", "Snažan uređaj s Leica kamerama i brzim punjenjem", "/images/xiaomi14pro.jpg", true, false, "Xiaomi 14 Pro", 899.99m },
                    { 6, "Apple", "Mobiteli", "Prošlogodišnji model po odličnoj cijeni, još uvijek odličan", "/images/iphone15.jpg", true, false, "iPhone 15", 799.99m },
                    { 7, "Apple", "Laptopi", "Najnoviji MacBook s M4 čipom za profesionalce", "/images/macbookpro14.jpg", true, false, "MacBook Pro 14\" M4", 2199.99m },
                    { 8, "Dell", "Laptopi", "Premium Windows laptop s InfinityEdge ekranom", "/images/dellxps15.jpg", true, false, "Dell XPS 15", 1899.99m },
                    { 9, "ASUS", "Laptopi", "Gaming laptop s RTX 4080 grafikom", "/images/rogzephyrus.jpg", true, false, "ASUS ROG Zephyrus G16", 2499.99m },
                    { 10, "Lenovo", "Laptopi", "Poslovni laptop vrhunske kvalitete", "/images/thinkpadx1.jpg", true, false, "Lenovo ThinkPad X1 Carbon", 1699.99m },
                    { 11, "HP", "Laptopi", "Convertible laptop s OLED ekranom", "/images/spectrex360.jpg", true, false, "HP Spectre x360", 1599.99m },
                    { 12, "Microsoft", "Laptopi", "Elegantni laptop s odličnom tastaturom", "/images/surfacelaptop6.jpg", true, false, "Microsoft Surface Laptop 6", 1399.99m },
                    { 13, "Apple", "Slušalice", "Premium bežične slušalice s aktivnim poništavanjem buke", "/images/airpodspro2.jpg", true, false, "AirPods Pro 2", 279.99m },
                    { 14, "Sony", "Slušalice", "Najbolje over-ear slušalice za poništavanje buke", "/images/sonywh1000xm5.jpg", true, false, "Sony WH-1000XM5", 399.99m },
                    { 15, "Bose", "Slušalice", "Vrhunski zvuk i udobnost za dugo nošenje", "/images/boseqc.jpg", true, false, "Bose QuietComfort Ultra", 429.99m },
                    { 16, "Samsung", "Slušalice", "Premijum earbuds s odličnom integracijom sa Samsung uređajima", "/images/galaxybuds3.jpg", true, false, "Samsung Galaxy Buds3 Pro", 249.99m },
                    { 17, "Jabra", "Slušalice", "Ergonomski dizajn s kristalno čistim zvukom", "/images/jabraelite10.jpg", true, false, "Jabra Elite 10", 279.99m },
                    { 18, "Sennheiser", "Slušalice", "Audiofilski zvuk s do 60 sati trajanja baterije", "/images/sennheisermomentum4.jpg", true, false, "Sennheiser Momentum 4", 379.99m },
                    { 19, "Apple", "Pametni Satovi", "Najnoviji Apple Watch s većim ekranom i bržim punjenjem", "/images/applewatch10.jpg", true, false, "Apple Watch Series 10", 449.99m },
                    { 20, "Samsung", "Pametni Satovi", "Premium Android smartwatch s health tracking-om", "/images/galaxywatch7.jpg", true, false, "Samsung Galaxy Watch 7", 349.99m },
                    { 21, "Garmin", "Pametni Satovi", "Rugged outdoor smartwatch za sportaše", "/images/garminfenix7.jpg", true, false, "Garmin Fenix 7", 699.99m },
                    { 22, "Google", "Pametni Satovi", "Elegantan dizajn s Fitbit integracijom", "/images/pixelwatch3.jpg", true, false, "Google Pixel Watch 3", 399.99m },
                    { 23, "Fitbit", "Pametni Satovi", "Health-focused smartwatch s EDA senzorom", "/images/fitbitsense3.jpg", true, false, "Fitbit Sense 3", 299.99m },
                    { 24, "Huawei", "Pametni Satovi", "Sat s dugim trajanjem baterije do 14 dana", "/images/huaweiwatchgt4.jpg", true, false, "Huawei Watch GT 4", 279.99m },
                    { 25, "Logitech", "Tipkovnice", "Premium bežična tipkovnica za produktivnost", "/images/mxkeyss.jpg", true, false, "Logitech MX Keys S", 119.99m },
                    { 26, "Corsair", "Tipkovnice", "Mehanička gaming tipkovnica s Cherry MX switchevima", "/images/corsairk70.jpg", true, false, "Corsair K70 RGB Pro", 179.99m },
                    { 27, "Keychron", "Tipkovnice", "Hot-swappable mehanička tipkovnica", "/images/keychronk8.jpg", true, false, "Keychron K8 Pro", 109.99m },
                    { 28, "Razer", "Tipkovnice", "Full-featured gaming tipkovnica s command dial-om", "/images/blackwidow.jpg", true, false, "Razer BlackWidow V4 Pro", 229.99m },
                    { 29, "Logitech", "Miševi", "Najbolji ergonomski miš za produktivnost", "/images/mxmaster3s.jpg", true, false, "Logitech MX Master 3S", 99.99m },
                    { 30, "Razer", "Miševi", "Lagani bežični gaming miš s Focus Pro senzorom", "/images/deathadderv3.jpg", true, false, "Razer DeathAdder V3 Pro", 149.99m },
                    { 31, "Logitech", "Miševi", "Ultra-lagani esports miš (60g)", "/images/gprosuperlight2.jpg", true, false, "Logitech G Pro X Superlight 2", 159.99m },
                    { 32, "SteelSeries", "Miševi", "Lagani gaming miš s 9 programabilnim tipkama", "/images/aerox5.jpg", true, false, "SteelSeries Aerox 5", 89.99m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_OrderId",
                table: "OrderItems",
                column: "OrderId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CartItems");

            migrationBuilder.DropTable(
                name: "OrderItems");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Orders");
        }
    }
}
