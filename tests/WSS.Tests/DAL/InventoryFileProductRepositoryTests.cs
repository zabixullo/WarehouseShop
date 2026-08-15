using WSS.DAL;
using WSS.DAL.Exceptions;

namespace WSS.Tests.DAL;

public class InventoryFileProductRepositoryTests : IDisposable
{
    private readonly List<string> _tempFiles = new();

    [Fact]
    public void GetAll_WithValidLines_ParsesAllProducts()
    {
        var path = WriteTempFile(
            "# comment line, should be ignored",
            "",
            "1|Cotton Bedsheet|BedLinens|Sheets|Cotton|24.99|40|White|LinoTex",
            "2|Ceramic Mug|Dishes|Cup|Ceramic|4.25|150|Green|EarthWorks");

        var repository = new InventoryFileProductRepository(path);
        var products = repository.GetAll();

        Assert.Equal(2, products.Count);
        Assert.Empty(repository.Warnings);
    }

    [Fact]
    public void GetAll_WithMalformedLine_SkipsItAndRecordsWarning()
    {
        var path = WriteTempFile(
            "1|Cotton Bedsheet|BedLinens|Sheets|Cotton|24.99|40|White|LinoTex",
            "2|Missing Fields|BedLinens|Sheets|Cotton|19.99",                       // wrong field count
            "3|Bad Price|Dishes|Plate|Ceramic|not_a_price|10|White|Royal Ceramics", // non-numeric price
            "4|Ceramic Mug|Dishes|Cup|Ceramic|4.25|150|Green|EarthWorks");

        var repository = new InventoryFileProductRepository(path);
        var products = repository.GetAll();

        Assert.Equal(2, products.Count);
        Assert.Equal(new[] { 1, 4 }, products.Select(p => p.Id));
        Assert.Equal(2, repository.Warnings.Count);
        Assert.Contains("Line 2", repository.Warnings[0]);
        Assert.Contains("Line 3", repository.Warnings[1]);
    }

    [Fact]
    public void GetAll_WhenFileMissing_ThrowsDataFileNotFoundException()
    {
        var repository = new InventoryFileProductRepository("/no/such/path/inventory.txt");

        Assert.Throws<DataFileNotFoundException>(() => repository.GetAll());
    }

    [Fact]
    public void GetAll_CalledTwice_ReturnsCachedResultWithoutRereading()
    {
        var path = WriteTempFile("1|Cotton Bedsheet|BedLinens|Sheets|Cotton|24.99|40|White|LinoTex");
        var repository = new InventoryFileProductRepository(path);

        var first = repository.GetAll();
        File.WriteAllText(path, string.Empty); // change on disk after first load
        var second = repository.GetAll();

        Assert.Same(first, second);
        Assert.Single(second);
    }

    private string WriteTempFile(params string[] lines)
    {
        var path = Path.Combine(Path.GetTempPath(), $"wss-tests-{Guid.NewGuid():N}.txt");
        File.WriteAllLines(path, lines);
        _tempFiles.Add(path);
        return path;
    }

    public void Dispose()
    {
        foreach (var path in _tempFiles)
        {
            if (File.Exists(path))
                File.Delete(path);
        }
    }
}
