using IGDB.Client.Client.Filters;
using JetBrains.Annotations;

namespace IGDB.Client.Test.Client.Filters;

[TestSubject(typeof(StringFilter))]
public class StringFilterTest
{
	[Fact]
	public void Build_Equal_WrapsValueInQuotes()
	{
		var filter = new StringFilter("name", StringOperator.Equal, "Portal");
		Assert.Equal("name = \"Portal\"", filter.Build());
	}

	[Fact]
	public void Build_NotEqual_WrapsValueInQuotes()
	{
		var filter = new StringFilter("name", StringOperator.NotEqual, "Portal");
		Assert.Equal("name != \"Portal\"", filter.Build());
	}

	[Fact]
	public void Build_StartsWithSensitive_AppendsTrailingWildcard()
	{
		var filter = new StringFilter("name", StringOperator.StartsWithSensitive, "Portal");
		Assert.Equal("name = \"Portal\"*", filter.Build());
	}

	[Fact]
	public void Build_StartsWithInsensitive_UsesTildeAndTrailingWildcard()
	{
		// Verified against a real working example: `where name ~ "starcr"*;`
		var filter = new StringFilter("name", StringOperator.StartsWithInsensitive, "starcr");
		Assert.Equal("name ~ \"starcr\"*", filter.Build());
	}

	// --- NOT independently verified against IGDB docs — these assert current
	// implementation behavior only. If you have a working request/response pair
	// exercising EndsWith or contains-style matching, replace these with that. ---

	[Fact]
	public void Build_EndsWithSensitive_PrependsLeadingWildcard()
	{
		var filter = new StringFilter("name", StringOperator.EndsWithSensitive, "Portal");
		Assert.Equal("name = *\"Portal\"", filter.Build());
	}

	[Fact]
	public void Build_EndsWithInsensitive_UsesTildeAndLeadingWildcard()
	{
		var filter = new StringFilter("name", StringOperator.EndsWithInsensitive, "Portal");
		Assert.Equal("name ~ *\"Portal\"", filter.Build());
	}

	[Fact]
	public void Build_MiddleSensitive_WrapsValueInWildcardsOnBothSides()
	{
		var filter = new StringFilter("name", StringOperator.MiddleSensitive, "orta");
		Assert.Equal("name = *\"orta\"*", filter.Build());
	}

	[Fact]
	public void Build_MiddleInsensitive_UsesTildeAndBothSideWildcards()
	{
		var filter = new StringFilter("name", StringOperator.MiddleInsensitive, "orta");
		Assert.Equal("name ~ *\"orta\"*", filter.Build());
	}

	// --- Value edge cases ---

	[Fact]
	public void Build_WithEmptyStringValue_ProducesEmptyQuotes()
	{
		var filter = new StringFilter("name", StringOperator.Equal, "");
		Assert.Equal("name = \"\"", filter.Build());
	}

	[Fact]
	public void Build_WithValueContainingDoubleQuote_DoesNotEscapeIt()
	{
		// Documents a real risk: if the value itself contains a `"`, the resulting
		// filter string is malformed / breaks out of the quoted literal early.
		// This is not a documented IGDB escaping rule — it's flagging that
		// StringFilter currently does no escaping at all.
		var filter = new StringFilter("name", StringOperator.Equal, "Half-Life: \"Alyx\"");

		var result = filter.Build();

		Assert.Equal("name = \"Half-Life: \"Alyx\"\"", result); // malformed but this is what's produced
	}

	[Fact]
	public void Build_UsesProvidedFieldNameVerbatim()
	{
		var filter = new StringFilter("involved_companies.company.name", StringOperator.Equal, "Valve");
		Assert.StartsWith("involved_companies.company.name ", filter.Build());
	}

	[Fact]
	public void Build_WithEnumOperatorOutOfRange_ThrowsArgumentOutOfRangeException()
	{
		var invalidOperator = (StringOperator)999;
		var filter = new StringFilter("name", invalidOperator, "Portal");

		var ex = Assert.Throws<ArgumentOutOfRangeException>(() => filter.Build());

		Assert.Equal("operator", ex.ParamName);
	}
}