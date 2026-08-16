using WSS.Domain;
using WSS.Domain.Enums;

namespace WSS.Infrastructure;

/// <summary>
/// Sample catalog data, migrated from the Semester 3 CSV file (data/inventory.txt).
/// Baked into the initial EF Core migration via <see cref="Configurations.ProductConfiguration"/>.
/// </summary>
internal static class SeedData
{
    public static IReadOnlyList<Product> Products { get; } = new[]
    {
        new Product(1, "Cotton Percale Bedsheet Set", ProductCategory.BedLinens, ProductSubCategory.Sheets, "Cotton", 24.99m, 40, "White", "LinoTex Textiles"),
        new Product(2, "Linen Fitted Sheet Queen", ProductCategory.BedLinens, ProductSubCategory.Sheets, "Linen", 39.50m, 22, "Sand", "Nordic Linen Co"),
        new Product(3, "Satin Pillowcase Pair", ProductCategory.BedLinens, ProductSubCategory.Pillowcase, "Satin", 14.25m, 60, "Ivory", "SilkRoute Home"),
        new Product(4, "Cotton Pillowcase Standard", ProductCategory.BedLinens, ProductSubCategory.Pillowcase, "Cotton", 8.99m, 85, "White", "LinoTex Textiles"),
        new Product(5, "Microfiber Duvet Cover King", ProductCategory.BedLinens, ProductSubCategory.DuvetCover, "Microfiber", 32.00m, 18, "Grey", "ComfortHome"),
        new Product(6, "Linen Duvet Cover Queen", ProductCategory.BedLinens, ProductSubCategory.DuvetCover, "Linen", 58.75m, 9, "Natural", "Nordic Linen Co"),
        new Product(7, "Wool Blend Blanket", ProductCategory.BedLinens, ProductSubCategory.Blanket, "Wool", 45.00m, 15, "Charcoal", "WarmNest"),
        new Product(8, "Fleece Throw Blanket", ProductCategory.BedLinens, ProductSubCategory.Blanket, "Fleece", 19.99m, 33, "Beige", "ComfortHome"),
        new Product(9, "Egyptian Cotton Sheet Set", ProductCategory.BedLinens, ProductSubCategory.Sheets, "Cotton", 64.00m, 12, "White", "Nile Textiles"),
        new Product(10, "Flannel Pillowcase", ProductCategory.BedLinens, ProductSubCategory.Pillowcase, "Flannel", 10.50m, 0, "Red", "WarmNest"),
        new Product(11, "Bamboo Fiber Duvet Cover", ProductCategory.BedLinens, ProductSubCategory.DuvetCover, "Bamboo", 41.20m, 7, "Sage", "EcoWeave"),
        new Product(12, "Chevron Weave Blanket", ProductCategory.BedLinens, ProductSubCategory.Blanket, "Cotton", 27.30m, 20, "Navy", "LinoTex Textiles"),
        new Product(13, "Porcelain Dinner Plate", ProductCategory.Dishes, ProductSubCategory.Plate, "Porcelain", 9.75m, 120, "White", "Royal Ceramics"),
        new Product(14, "Ceramic Side Plate", ProductCategory.Dishes, ProductSubCategory.Plate, "Ceramic", 5.40m, 95, "Blue", "Royal Ceramics"),
        new Product(15, "Stoneware Soup Bowl", ProductCategory.Dishes, ProductSubCategory.Bowl, "Stoneware", 7.20m, 80, "Terracotta", "EarthWorks"),
        new Product(16, "Porcelain Cereal Bowl", ProductCategory.Dishes, ProductSubCategory.Bowl, "Porcelain", 6.10m, 70, "White", "Royal Ceramics"),
        new Product(17, "Bone China Teacup", ProductCategory.Dishes, ProductSubCategory.Cup, "Bone China", 11.00m, 50, "Ivory", "Royal Ceramics"),
        new Product(18, "Ceramic Mug", ProductCategory.Dishes, ProductSubCategory.Cup, "Ceramic", 4.25m, 150, "Green", "EarthWorks"),
        new Product(19, "Stainless Steel Cutlery Set", ProductCategory.Dishes, ProductSubCategory.Cutlery, "Stainless Steel", 29.99m, 40, "Silver", "SteelCraft"),
        new Product(20, "Bamboo Cutlery Set", ProductCategory.Dishes, ProductSubCategory.Cutlery, "Bamboo", 15.60m, 25, "Natural", "EcoWeave"),
        new Product(21, "Non-Stick Frying Pan", ProductCategory.Dishes, ProductSubCategory.Cookware, "Aluminum", 22.40m, 30, "Black", "SteelCraft"),
        new Product(22, "Cast Iron Skillet", ProductCategory.Dishes, ProductSubCategory.Cookware, "Cast Iron", 38.90m, 14, "Black", "IronForge"),
        new Product(23, "Stainless Steel Saucepan", ProductCategory.Dishes, ProductSubCategory.Cookware, "Stainless Steel", 33.15m, 18, "Silver", "SteelCraft"),
        new Product(24, "Porcelain Serving Platter", ProductCategory.Dishes, ProductSubCategory.Plate, "Porcelain", 18.50m, 10, "White", "Royal Ceramics"),
        new Product(25, "Ceramic Salad Bowl", ProductCategory.Dishes, ProductSubCategory.Bowl, "Ceramic", 13.00m, 0, "Yellow", "EarthWorks"),
        new Product(26, "Glass Tumbler Cup", ProductCategory.Dishes, ProductSubCategory.Cup, "Glass", 3.80m, 200, "Clear", "GlassWorks"),
        new Product(27, "Silk Pillowcase Deluxe", ProductCategory.BedLinens, ProductSubCategory.Pillowcase, "Silk", 22.00m, 5, "Champagne", "SilkRoute Home"),
        new Product(28, "Jacquard Bedsheet Set", ProductCategory.BedLinens, ProductSubCategory.Sheets, "Cotton Blend", 29.75m, 27, "Multicolor", "Nile Textiles"),
    };
}
