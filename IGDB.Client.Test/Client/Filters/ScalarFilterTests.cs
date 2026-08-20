using IGDB.Client.Client.Filters;
using JetBrains.Annotations;

namespace IGDB.Client.Test.Client.Filters;

[TestSubject(typeof(ScalarFilter<int>))]
public class ScalarFilterTests
{
	[Theory]
	[InlineData(ComparisonOperator.Equal, "rating = 80")]
	[InlineData(ComparisonOperator.NotEqual, "rating != 80")]
	[InlineData(ComparisonOperator.GreaterThan, "rating > 80")]
	[InlineData(ComparisonOperator.GreaterThanOrEqual, "rating >= 80")]
	[InlineData(ComparisonOperator.LessThan, "rating < 80")]
	[InlineData(ComparisonOperator.LessThanOrEqual, "rating <= 80")]
	public void Build_WithIntValue_ReturnsExpectedFragment(ComparisonOperator @operator, string expected)
	{
		var filter = new ScalarFilter<int>("rating", @operator, 80);

		var result = filter.Build();

		Assert.Equal(expected, result);
	}

	[Fact]
	public void Build_WithDoubleValue_FormatsValueCorrectly()
	{
		var filter = new ScalarFilter<double>("rating", ComparisonOperator.GreaterThan, 79.5);

		var result = filter.Build();

		Assert.Equal("rating > 79.5", result);
	}

	[Fact]
	public void Build_WithBoolValue_FormatsValueCorrectly()
	{
		var filter = new ScalarFilter<bool>("is_active", ComparisonOperator.Equal, true);

		var result = filter.Build();

		Assert.Equal("is_active = True", result);
	}

	[Fact]
	public void Build_WithEnumOperatorOutOfRange_ThrowsArgumentOutOfRangeException()
	{
		var invalidOperator = (ComparisonOperator)999;
		var filter = new ScalarFilter<int>("rating", invalidOperator, 80);

		var ex = Assert.Throws<ArgumentOutOfRangeException>(() => filter.Build());

		Assert.Equal("operator", ex.ParamName);
	}

	[Fact]
	public void Build_UsesProvidedFieldName()
	{
		var filter = new ScalarFilter<int>("aggregated_rating", ComparisonOperator.LessThan, 50);

		var result = filter.Build();

		Assert.StartsWith("aggregated_rating", result);
	}
}