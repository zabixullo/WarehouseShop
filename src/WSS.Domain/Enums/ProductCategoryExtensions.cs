namespace WSS.Domain.Enums;

public static class ProductCategoryExtensions
{
    private static readonly ProductSubCategory[] BedLinensSubCategories =
    {
        ProductSubCategory.Sheets,
        ProductSubCategory.Pillowcase,
        ProductSubCategory.DuvetCover,
        ProductSubCategory.Blanket
    };

    private static readonly ProductSubCategory[] DishesSubCategories =
    {
        ProductSubCategory.Plate,
        ProductSubCategory.Bowl,
        ProductSubCategory.Cup,
        ProductSubCategory.Cutlery,
        ProductSubCategory.Cookware
    };

    public static bool AllowsSubCategory(this ProductCategory category, ProductSubCategory subCategory) =>
        category switch
        {
            ProductCategory.BedLinens => BedLinensSubCategories.Contains(subCategory),
            ProductCategory.Dishes => DishesSubCategories.Contains(subCategory),
            _ => false
        };
}
