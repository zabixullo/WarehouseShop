using WSS.Controller;

namespace WSS.UnitTests.Controller;

public class CommandParserTests
{
    [Fact]
    public void Parse_SimpleCommand_SplitsNameAndArgs()
    {
        var (name, args) = CommandParser.Parse("SEARCH category=Dishes minPrice=5");

        Assert.Equal("SEARCH", name);
        Assert.Equal(new[] { "category=Dishes", "minPrice=5" }, args);
    }

    [Fact]
    public void Parse_CommandNameIsCaseInsensitiveAndUppercased()
    {
        var (name, _) = CommandParser.Parse("list price desc");

        Assert.Equal("LIST", name);
    }

    [Fact]
    public void Parse_BlankInput_ReturnsEmpty()
    {
        var (name, args) = CommandParser.Parse("   ");

        Assert.Equal(string.Empty, name);
        Assert.Empty(args);
    }

    [Fact]
    public void Parse_QuotedValueWithSpaces_StaysOneArgumentWithQuotesStripped()
    {
        var (name, args) = CommandParser.Parse(
            "ADD name=\"Egyptian Cotton Duvet\" category=BedLinens subcategory=DuvetCover price=79.99 quantity=6");

        Assert.Equal("ADD", name);
        Assert.Equal(new[]
        {
            "name=Egyptian Cotton Duvet",
            "category=BedLinens",
            "subcategory=DuvetCover",
            "price=79.99",
            "quantity=6"
        }, args);
    }

    [Fact]
    public void Parse_QuotedBareWord_IsOneArgumentWithSpace()
    {
        var (_, args) = CommandParser.Parse("SEARCH \"Cotton Sheet\"");

        Assert.Equal(new[] { "Cotton Sheet" }, args);
    }

    [Fact]
    public void Parse_MultipleQuotedValues_EachStaysSeparate()
    {
        var (_, args) = CommandParser.Parse("UPDATE 1 name=\"New Name\" supplier=\"Acme Co\"");

        Assert.Equal(new[] { "1", "name=New Name", "supplier=Acme Co" }, args);
    }
}
