using System.Linq.Expressions;
using Synergy.Contracts.Requirements;
using Synergy.Documentation.Annotations;

namespace Synergy.Documentation.Tests.Comments;

public class AnnotationEraserTests
{
    private static readonly Business.Principle LocationsAreListedInNameOrder = Business
        .Rule("Locations are listed in name order")
        .Details("Without a sort parameter the Locations are listed by Name.");

    private static readonly Technical.Principle NamesAreComparedOrdinally = Technical
        .Rule("Names are compared ordinally")
        .Details("Sorting does not depend on the culture of the server.");

    private record Location(string Name, bool IsDeleted);

    [Fact]
    public void ErasesBusinessRuleAnnotationsFromExpressionTree()
    {
        Expression<Func<Location, string>> sortKey = location => location.Name.Satisfies(LocationsAreListedInNameOrder);

        var erased = (LambdaExpression)AnnotationEraser.Erase(sortKey);

        Assert.Equal("location => location.Name", erased.ToString());
    }

    [Fact]
    public void ErasesTechnicalRuleAnnotationsFromExpressionTree()
    {
        Expression<Func<Location, string>> sortKey = location => location.Name.Satisfies(NamesAreComparedOrdinally);

        var erased = (LambdaExpression)AnnotationEraser.Erase(sortKey);

        Assert.Equal("location => location.Name", erased.ToString());
    }

    [Fact]
    public void ErasesChainedNotesFromExpressionTree()
    {
        Expression<Func<Location, bool>> filter = location
            => (!location.IsDeleted).Because("deleted locations are retained for history").Satisfies((object)"any principle");

        var erased = (LambdaExpression)AnnotationEraser.Erase(filter);

        Assert.Equal("location => Not(location.IsDeleted)", erased.ToString());
    }

    [Fact]
    public void KeepsOtherMethodCalls()
    {
        Expression<Func<Location, string>> key = location => location.Name.Trim().ToLowerInvariant();

        var erased = AnnotationEraser.Erase(key);

        Assert.Same(key, erased);
    }

    [Fact]
    public void ErasedQueryReturnsTheSameResult()
    {
        var locations = new[] { new Location("Zurich", false), new Location("Geneva", false), new Location("Basel", true) }.AsQueryable();
        var query = locations
            .Where(location => (!location.IsDeleted).Satisfies(LocationsAreListedInNameOrder))
            .OrderBy(location => location.Name.Satisfies(LocationsAreListedInNameOrder))
            .Select(location => location.Name);

        var erased = locations.Provider.CreateQuery<string>(AnnotationEraser.Erase(query.Expression));

        Assert.DoesNotContain("Satisfies", erased.Expression.ToString());
        Assert.Equal(new[] { "Geneva", "Zurich" }, erased.ToArray());
    }
}
