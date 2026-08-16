using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WSS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Category = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    SubCategory = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Material = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Price = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: false),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false),
                    Color = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Supplier = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false),
                    Username = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Role = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Category", "Color", "Material", "Name", "Price", "Quantity", "SubCategory", "Supplier" },
                values: new object[,]
                {
                    { 1, "BedLinens", "White", "Cotton", "Cotton Percale Bedsheet Set", 24.99m, 40, "Sheets", "LinoTex Textiles" },
                    { 2, "BedLinens", "Sand", "Linen", "Linen Fitted Sheet Queen", 39.50m, 22, "Sheets", "Nordic Linen Co" },
                    { 3, "BedLinens", "Ivory", "Satin", "Satin Pillowcase Pair", 14.25m, 60, "Pillowcase", "SilkRoute Home" },
                    { 4, "BedLinens", "White", "Cotton", "Cotton Pillowcase Standard", 8.99m, 85, "Pillowcase", "LinoTex Textiles" },
                    { 5, "BedLinens", "Grey", "Microfiber", "Microfiber Duvet Cover King", 32.00m, 18, "DuvetCover", "ComfortHome" },
                    { 6, "BedLinens", "Natural", "Linen", "Linen Duvet Cover Queen", 58.75m, 9, "DuvetCover", "Nordic Linen Co" },
                    { 7, "BedLinens", "Charcoal", "Wool", "Wool Blend Blanket", 45.00m, 15, "Blanket", "WarmNest" },
                    { 8, "BedLinens", "Beige", "Fleece", "Fleece Throw Blanket", 19.99m, 33, "Blanket", "ComfortHome" },
                    { 9, "BedLinens", "White", "Cotton", "Egyptian Cotton Sheet Set", 64.00m, 12, "Sheets", "Nile Textiles" },
                    { 10, "BedLinens", "Red", "Flannel", "Flannel Pillowcase", 10.50m, 0, "Pillowcase", "WarmNest" },
                    { 11, "BedLinens", "Sage", "Bamboo", "Bamboo Fiber Duvet Cover", 41.20m, 7, "DuvetCover", "EcoWeave" },
                    { 12, "BedLinens", "Navy", "Cotton", "Chevron Weave Blanket", 27.30m, 20, "Blanket", "LinoTex Textiles" },
                    { 13, "Dishes", "White", "Porcelain", "Porcelain Dinner Plate", 9.75m, 120, "Plate", "Royal Ceramics" },
                    { 14, "Dishes", "Blue", "Ceramic", "Ceramic Side Plate", 5.40m, 95, "Plate", "Royal Ceramics" },
                    { 15, "Dishes", "Terracotta", "Stoneware", "Stoneware Soup Bowl", 7.20m, 80, "Bowl", "EarthWorks" },
                    { 16, "Dishes", "White", "Porcelain", "Porcelain Cereal Bowl", 6.10m, 70, "Bowl", "Royal Ceramics" },
                    { 17, "Dishes", "Ivory", "Bone China", "Bone China Teacup", 11.00m, 50, "Cup", "Royal Ceramics" },
                    { 18, "Dishes", "Green", "Ceramic", "Ceramic Mug", 4.25m, 150, "Cup", "EarthWorks" },
                    { 19, "Dishes", "Silver", "Stainless Steel", "Stainless Steel Cutlery Set", 29.99m, 40, "Cutlery", "SteelCraft" },
                    { 20, "Dishes", "Natural", "Bamboo", "Bamboo Cutlery Set", 15.60m, 25, "Cutlery", "EcoWeave" },
                    { 21, "Dishes", "Black", "Aluminum", "Non-Stick Frying Pan", 22.40m, 30, "Cookware", "SteelCraft" },
                    { 22, "Dishes", "Black", "Cast Iron", "Cast Iron Skillet", 38.90m, 14, "Cookware", "IronForge" },
                    { 23, "Dishes", "Silver", "Stainless Steel", "Stainless Steel Saucepan", 33.15m, 18, "Cookware", "SteelCraft" },
                    { 24, "Dishes", "White", "Porcelain", "Porcelain Serving Platter", 18.50m, 10, "Plate", "Royal Ceramics" },
                    { 25, "Dishes", "Yellow", "Ceramic", "Ceramic Salad Bowl", 13.00m, 0, "Bowl", "EarthWorks" },
                    { 26, "Dishes", "Clear", "Glass", "Glass Tumbler Cup", 3.80m, 200, "Cup", "GlassWorks" },
                    { 27, "BedLinens", "Champagne", "Silk", "Silk Pillowcase Deluxe", 22.00m, 5, "Pillowcase", "SilkRoute Home" },
                    { 28, "BedLinens", "Multicolor", "Cotton Blend", "Jacquard Bedsheet Set", 29.75m, 27, "Sheets", "Nile Textiles" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
