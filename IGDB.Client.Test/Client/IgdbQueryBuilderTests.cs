using IGDB.Client.Client;
using IGDB.Client.Client.Filters;
using IGDB.Client.Client.Sorting;
using IGDB.Client.Test.Data;
using JetBrains.Annotations;

namespace IGDB.Client.Test.Client;

[TestSubject(typeof(IgdbQueryBuilder<>))]
public class IgdbQueryBuilderTests
{
	private readonly IgdbQueryBuilder<TestModel> _sut = new();

	[Fact]
	public void Fields_Turns_Into_Query_String_From_Expression()
	{
		_sut.SetFields(a => a.Name);

		Assert.StartsWith("fields name;",
			_sut.Build()); // The builder automatically adds offset field so cannot use equals
	}

	[Fact]
	public void Fields_Turns_Into_Query_String_With_Inner_Object_From_Expression()
	{
		_sut.SetFields(a => a.Name, a => a.Inner.Name);

		Assert.StartsWith("fields name,inner.name;",
			_sut.Build()); // The builder automatically adds offset field so cannot use equals
	}

	[Fact]
	public void Fields_Turns_Into_Query_String_From_Array()
	{
		_sut.SetFields(["name"]);

		Assert.StartsWith("fields name;",
			_sut.Build()); // The builder automatically adds offset field so cannot use equals
	}

	[Fact]
	public void Fields_Turns_Into_Query_String_With_Inner_Object_From_Array()
	{
		_sut.SetFields(["name", "inner.name"]);

		Assert.StartsWith("fields name,inner.name;",
			_sut.Build()); // The builder automatically adds offset field so cannot use equals
	}

	[Fact]
	public void Add_All_Fields_Turns_Into_Query_String()
	{
		_sut.AddAllFields(a => a.Inner);

		Assert.StartsWith("fields inner.*;", _sut.Build());
	}

	[Fact]
	public void Set_Exclude_Fields_Turns_Into_Query_String()
	{
		_sut.SetExcludeFields(a => a.Name);

		Assert.StartsWith("excludes name;", _sut.Build());
	}

	[Fact]
	public void Set_Filter_Turns_Into_Query_String()
	{
		var filter = Filter<TestModel>.Equal(a => a.Name, "TEST NAME");
		_sut.AddFilter(filter);

		Assert.Contains($"where {filter.Build()}", _sut.Build());
	}

	[Fact]
	public void Set_Filter_Group_Turns_Into_Query_String()
	{
		var nameFilter = Filter<TestModel>.Equal(a => a.Name, "TEST NAME");
		var idFilter = Filter<TestModel>.Equal(a => a.Id, 1);

		var filterGroup = new FilterGroup()
			.Add(nameFilter)
			.Add(idFilter);

		_sut.AddFilter(filterGroup);

		Assert.Contains($"where ({nameFilter.Build()} & {idFilter.Build()});", _sut.Build());
	}


	[Fact]
	public void Set_Limit_Turns_Into_Query_String()
	{
		_sut.SetLimit(100);

		Assert.Contains("limit 100;", _sut.Build());
	}

	[Fact]
	public void Default_Limit_Turns_Into_Query_String()
	{
		Assert.Contains($"limit {_sut.DefaultLimit};", _sut.Build());
	}


	[Fact]
	public void Set_Offset_Turns_Into_Query_String()
	{
		_sut.SetOffset(100);

		Assert.Contains("offset 100;", _sut.Build());
	}

	[Fact]
	public void Default_Offset_Turns_Into_Query_String()
	{
		Assert.Contains($"offset {_sut.DefaultOffset};", _sut.Build());
	}

	[Fact]
	public void Set_Order_By_Turns_Into_Query_String()
	{
		_sut.SetSort(SortExpression.For<TestModel>(a => a.Name, SortDirection.Descending));

		Assert.Contains("sort name desc;", _sut.Build());
	}

	[Fact]
	public void Filters_Are_Chaned_Porperly_By_Logical_Operator()
	{
		var nameFilter = Filter<TestModel>.Equal(a => a.Name, "TEST NAME");
		var idFilter = Filter<TestModel>.Equal(a => a.Id, 1);

		_sut.AddFilter(nameFilter);
		_sut.AddFilter(idFilter);
		_sut.SetLogicalOperator(LogicalOperator.Or);

		Assert.Contains($"where {nameFilter.Build()} | {idFilter.Build()}", _sut.Build());
	}
}