using IGDB.Client.Client.Filters;
using JetBrains.Annotations;

namespace IGDB.Client.Test.Client.Filters;

[TestSubject(typeof(ListFilter<int>))]
public class ListFilterTests
{
	[Theory]
	[InlineData(ListOperator.InAnd, "genres = [1,2,3]")]
	[InlineData(ListOperator.NotInAnd, "genres ![1,2,3]")]
	[InlineData(ListOperator.InOr, "genres = (1,2,3)")]
	[InlineData(ListOperator.NotInOr, "genres !(1,2,3)")]
	[InlineData(ListOperator.ExactList, "genres = {1,2,3}")]
	public void Build_WithEachOperator_MatchesApicalypseSpec(ListOperator @operator, string expected)
	{
		var filter = new ListFilter<int>("genres", @operator, new[] { 1, 2, 3 });

		var result = filter.Build();

		Assert.Equal(expected, result);
	}

	[Theory]
	[InlineData(ListOperator.NotInAnd)]
	[InlineData(ListOperator.NotInOr)]
	public void Build_WithNegatedOperators_NeverUsesBangEquals(ListOperator @operator)
	{
		// Regression guard: it's easy to accidentally write "!=" here instead of the
		// spec's "!" — this failed against the code as originally written.
		var filter = new ListFilter<int>("genres", @operator, new[] { 1, 2, 3 });

		var result = filter.Build();

		Assert.DoesNotContain("!=", result);
	}

	[Fact]
	public void Build_SingleValue_MatchesSpecShorthandEquivalence()
	{
		// Spec: "where genres = 1" is documented as equivalent to "where genres = {1}"
		var filter = new ListFilter<int>("genres", ListOperator.ExactList, new[] { 1 });
		Assert.Equal("genres = {1}", filter.Build());
	}

	// --- Value formatting ---

	[Fact]
	public void Build_WithSingleValue_DoesNotAddTrailingComma()
	{
		var filter = new ListFilter<int>("genres", ListOperator.InOr, new[] { 12 });
		Assert.Equal("genres = (12)", filter.Build());
	}

	[Fact]
	public void Build_WithEmptyValues_ProducesEmptyBracketPair()
	{
		// Spec doesn't document empty-list behavior explicitly; asserting current shape
		// so any future change here is a deliberate decision, not an accident.
		var filter = new ListFilter<int>("genres", ListOperator.InAnd, Array.Empty<int>());
		Assert.Equal("genres = []", filter.Build());
	}

	[Fact]
	public void Build_EvaluatesValuesLazily_AtBuildTime()
	{
		var values = new List<int> { 1, 2 };
		var filter = new ListFilter<int>("genres", ListOperator.InOr, values);

		values.Add(3);

		Assert.Equal("genres = (1,2,3)", filter.Build());
	}

	[Fact]
	public void Build_UsesProvidedFieldNameVerbatim()
	{
		var filter = new ListFilter<int>("involved_companies.company", ListOperator.InAnd, new[] { 5 });
		Assert.StartsWith("involved_companies.company ", filter.Build());
	}

	[Fact]
	public void Build_WithEnumOperatorOutOfRange_ThrowsArgumentOutOfRangeException()
	{
		var invalidOperator = (ListOperator)999;
		var filter = new ListFilter<int>("genres", invalidOperator, new[] { 1 });

		var ex = Assert.Throws<ArgumentOutOfRangeException>(() => filter.Build());

		Assert.Equal("operator", ex.ParamName);
	}
}