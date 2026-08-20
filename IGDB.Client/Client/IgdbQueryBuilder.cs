using System.Linq.Expressions;
using System.Text;
using IGDB.Client.Client.Filters;
using IGDB.Client.Client.Sorting;
using IGDB.Client.Helpers;
using IGDB.Client.Models;

namespace IGDB.Client.Client;

public sealed class IgdbQueryBuilder<T> : IIgdbQueryBuilder where T : BaseIgdbEntity
{
	public int DefaultLimit => 10;
	public int DefaultOffset => 0;

	public IgdbQueryBuilder()
	{
		_limit = DefaultLimit;
		_offset = DefaultOffset;
	}

	private readonly List<string> _fields = [];
	private readonly List<string> _exclude = [];
	private readonly List<string> _filters = [];
	private string _sort = "";
	private string _search = "";

	private int _limit;
	private int _offset;
	private LogicalOperator _logicalOperator = LogicalOperator.And;


	public IgdbQueryBuilder<T> SetFields(params Expression<Func<T, object?>>[] fields)
	{
		foreach (var field in fields)
		{
			var fieldName = ExpressionToJsonFieldConverter.Convert(field);
			_fields.Add(fieldName);
		}

		return this;
	}

	public IgdbQueryBuilder<T> SetFields(string[] fields)
	{
		_fields.AddRange(fields);

		return this;
	}


	public IgdbQueryBuilder<T> AddAllFields(params Expression<Func<T, object?>>[] fields)
	{
		foreach (var field in fields)
		{
			var fieldName = ExpressionToJsonFieldConverter.Convert(field);
			fieldName += ".*";
			_fields.Add(fieldName);
		}

		return this;
	}

	public IgdbQueryBuilder<T> SetExcludeFields(params Expression<Func<T, object?>>[] fields)
	{
		foreach (var field in fields)
		{
			var fieldName = ExpressionToJsonFieldConverter.Convert(field);
			_exclude.Add(fieldName);
		}

		return this;
	}

	public IgdbQueryBuilder<T> AddFilter(IFilterExpression filter)
	{
		_filters.Add(filter.Build());
		return this;
	}

	public IgdbQueryBuilder<T> AddFilter(FilterGroup filterGroup)
	{
		_filters.Add(filterGroup.Build());
		return this;
	}

	public IgdbQueryBuilder<T> SetLogicalOperator(LogicalOperator logicalOperator)
	{
		_logicalOperator = logicalOperator;
		return this;
	}

	public IgdbQueryBuilder<T> SetSort(SortExpression sort)
	{
		_sort = sort.Build();

		return this;
	}

	public IgdbQueryBuilder<T> SetSearch(string search)
	{
		_search = search;

		return this;
	}

	public IgdbQueryBuilder<T> SetLimit(int limit)
	{
		if (limit > IgdbDefaults.IgdbMaxEntityLimit)
			limit = IgdbDefaults.IgdbMaxEntityLimit;

		_limit = limit;

		return this;
	}

	public IgdbQueryBuilder<T> SetOffset(int offset)
	{
		_offset = offset;
		return this;
	}


	public string Build()
	{
		var sb = new StringBuilder();

		if (_fields.Count > 0)
			sb.AppendLine("fields " + string.Join(",", _fields) + ";");

		if (_exclude.Count > 0)
			sb.AppendLine("excludes " + string.Join(",", _exclude) + ";");

		if (_filters.Count > 0)
		{
			var op = _logicalOperator switch
			{
				LogicalOperator.And => '&',
				LogicalOperator.Or => '|',
				_ => throw new ArgumentOutOfRangeException("Invalid LogicalOperator: " + _logicalOperator)
			};

			sb.AppendLine("where " + string.Join($" {op} ", _filters) + ";");
		}

		if (!string.IsNullOrEmpty(_sort))
			sb.AppendLine("sort " + _sort + ";");

		if (!string.IsNullOrEmpty(_search))
			sb.AppendLine("search \"" + _search + "\";");

		sb.AppendLine("limit " + _limit + ";");

		sb.AppendLine("offset " + _offset + ";");

		return sb.ToString();
	}
}