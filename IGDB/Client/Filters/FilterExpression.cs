using IGDB.Models;

namespace IGDB.Client.Filters;

public interface IFilterExpression
{
	public string Field { get; }
	public QueryType Operator { get; }
	
	public string Build();
}