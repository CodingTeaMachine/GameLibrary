using IGDB.Client.Client.Filters;
using JetBrains.Annotations;

namespace IGDB.Client.Test.Client.Filters;

[TestSubject(typeof(NullFilter))]
public class NullFilterTest
{
	[Fact]
	public void Build_Null_ProducesEqualsNull()
	{
		var filter = new NullFilter("version_parent", NullOperator.Null);
		Assert.Equal("version_parent = null", filter.Build());
	}

	[Fact]
	public void Build_NotNull_ProducesNotEqualsNull()
	{
		var filter = new NullFilter("version_parent", NullOperator.NotNull);
		Assert.Equal("version_parent != null", filter.Build());
	}

	[Fact]
	public void Build_Null_DoesNotQuoteTheNullLiteral()
	{
		// Guards against a regression where someone "fixes" this to look like
		// StringFilter and wraps null in quotes — `"null"` is a different value
		// entirely (a literal string) to the Apicalypse null literal.
		var filter = new NullFilter("summary", NullOperator.Null);

		var result = filter.Build();

		Assert.DoesNotContain("\"null\"", result);
		Assert.Contains("= null", result);
	}

	[Fact]
	public void Build_UsesProvidedFieldNameVerbatim()
	{
		var filter = new NullFilter("involved_companies.company", NullOperator.NotNull);
		Assert.StartsWith("involved_companies.company ", filter.Build());
	}

	[Fact]
	public void Build_WithFieldContainingDotNotation_PreservesDots()
	{
		// Nested/reference fields are common in IGDB queries (e.g. game.platforms).
		// Confirms NullFilter doesn't mangle or reject dotted field paths.
		var filter = new NullFilter("release_dates.date", NullOperator.Null);
		Assert.Equal("release_dates.date = null", filter.Build());
	}

	[Fact]
	public void Build_WithEnumOperatorOutOfRange_ThrowsArgumentOutOfRangeException()
	{
		var invalidOperator = (NullOperator)999;
		var filter = new NullFilter("summary", invalidOperator);

		var ex = Assert.Throws<ArgumentOutOfRangeException>(() => filter.Build());

		Assert.Equal("operator", ex.ParamName);
	}
}