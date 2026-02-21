using System.Linq.Expressions;
using IGDB.Client.Filters;
using IGDB.Client.Sorting;
using IGDB.Models;

namespace IGDB.Client;

public interface IIgdbQueryBuilder
{
	string Build();
}