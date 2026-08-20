using IGDB.Client.Client.Filters;
using JetBrains.Annotations;

namespace IGDB.Client.Test.Client.Filters;

[TestSubject(typeof(FilterGroup))]
public class FilterGroupTest
{
	private sealed class FakeFilter(string fragment) : IFilterExpression
	{
		public string Build() => fragment;
	}

	// --- Confirmed against Apicalypse spec: "&" = AND, "|" = OR ---

	[Fact]
	public void Build_DefaultOperator_JoinsWithAmpersand()
	{
		var group = new FilterGroup()
			.Add(new FakeFilter("a = 1"))
			.Add(new FakeFilter("b = 2"));

		Assert.Equal("(a = 1 & b = 2)", group.Build());
	}

	[Fact]
	public void Build_ExplicitAnd_JoinsWithAmpersand()
	{
		var group = new FilterGroup(LogicalOperator.And)
			.Add(new FakeFilter("a = 1"))
			.Add(new FakeFilter("b = 2"));

		Assert.Equal("(a = 1 & b = 2)", group.Build());
	}

	[Fact]
	public void Build_Or_JoinsWithPipe()
	{
		var group = new FilterGroup(LogicalOperator.Or)
			.Add(new FakeFilter("a = 1"))
			.Add(new FakeFilter("b = 2"));

		Assert.Equal("(a = 1 | b = 2)", group.Build());
	}

	[Fact]
	public void Build_WithThreeFilters_JoinsAllWithSameOperator()
	{
		var group = new FilterGroup(LogicalOperator.Or)
			.Add(new FakeFilter("a = 1"))
			.Add(new FakeFilter("b = 2"))
			.Add(new FakeFilter("c = 3"));

		Assert.Equal("(a = 1 | b = 2 | c = 3)", group.Build());
	}

	// --- Parenthesization: an implementation decision, not spec-mandated.
	// These pin down the current behavior deliberately so any change is a
	// conscious choice. ---

	[Fact]
	public void Build_WithSingleFilter_DoesNotWrapInParentheses()
	{
		var group = new FilterGroup().Add(new FakeFilter("a = 1"));

		Assert.Equal("a = 1", group.Build());
	}

	[Fact]
	public void Build_WithMultipleFilters_WrapsInParentheses()
	{
		var group = new FilterGroup()
			.Add(new FakeFilter("a = 1"))
			.Add(new FakeFilter("b = 2"));

		var result = group.Build();

		Assert.StartsWith("(", result);
		Assert.EndsWith(")", result);
	}

	[Fact]
	public void Build_WithNoFilters_ReturnsEmptyString()
	{
		// Count is 0, so the ternary takes the "joined" branch, and
		// string.Join over an empty sequence is "". Not obviously intentional
		// behavior — worth deciding whether an empty group should even be
		// buildable, or should throw instead.
		var group = new FilterGroup();

		Assert.Equal(string.Empty, group.Build());
	}

	// --- Nesting: FilterGroup implementing IFilterExpression means it can
	// contain other FilterGroups. This is new behavior enabled by shrinking
	// the interface earlier, so it deserves explicit coverage. ---

	[Fact]
	public void Build_WithNestedGroup_ComposesInnerParenthesesCorrectly()
	{
		var inner = new FilterGroup(LogicalOperator.Or)
			.Add(new FakeFilter("b = 2"))
			.Add(new FakeFilter("c = 3"));

		var outer = new FilterGroup(LogicalOperator.And)
			.Add(new FakeFilter("a = 1"))
			.Add(inner);

		Assert.Equal("(a = 1 & (b = 2 | c = 3))", outer.Build());
	}

	[Fact]
	public void Build_WithNestedSingleFilterGroup_DoesNotDoubleWrap()
	{
		// A nested group containing exactly one filter shouldn't itself add
		// parentheses, since FilterGroup only wraps when Count > 1.
		var inner = new FilterGroup(LogicalOperator.Or).Add(new FakeFilter("b = 2"));

		var outer = new FilterGroup(LogicalOperator.And)
			.Add(new FakeFilter("a = 1"))
			.Add(inner);

		Assert.Equal("(a = 1 & b = 2)", outer.Build());
	}

	// --- Add() chaining / mutation ---

	[Fact]
	public void Add_ReturnsSameInstance_ForChaining()
	{
		var group = new FilterGroup();

		var result = group.Add(new FakeFilter("a = 1"));

		Assert.Same(group, result);
	}

	[Fact]
	public void Build_CalledTwice_ProducesSameResult()
	{
		// Build() should be a pure read, not something that consumes or
		// mutates _filters as a side effect.
		var group = new FilterGroup()
			.Add(new FakeFilter("a = 1"))
			.Add(new FakeFilter("b = 2"));

		var first = group.Build();
		var second = group.Build();

		Assert.Equal(first, second);
	}

	[Fact]
	public void Build_WithEnumOperatorOutOfRange_ThrowsArgumentOutOfRangeException()
	{
		var invalidOperator = (LogicalOperator)999;
		var group = new FilterGroup(invalidOperator).Add(new FakeFilter("a = 1"));

		var ex = Assert.Throws<ArgumentOutOfRangeException>(() => group.Build());

		Assert.Equal("operator", ex.ParamName);
	}

	// --- Integration: confirms FilterGroup composes correctly with the real
	// internal filter classes, not just the fake. This is the interaction
	// surface that per-class unit tests can't catch on their own. ---

	[Fact]
	public void Build_WithRealFilterClasses_ProducesCorrectCombinedQuery()
	{
		var group = new FilterGroup(LogicalOperator.And)
			.Add(new ScalarFilter<int>("rating", ComparisonOperator.GreaterThan, 80))
			.Add(new StringFilter("name", StringOperator.Equal, "Portal"))
			.Add(new NullFilter("summary", NullOperator.NotNull));

		var result = group.Build();

		Assert.Equal("(rating > 80 & name = \"Portal\" & summary != null)", result);
	}
}