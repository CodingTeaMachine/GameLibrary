using IGDB.Client.Models;

namespace IGDB.Client.Test.Data;

public class TestModel : BaseIgdbEntity
{
	public string Name { get; set; } = "TEST NAME";
	public InnerModel Inner { get; set; } = new();
}

public class InnerModel : BaseIgdbEntity
{
	public string Name { get; set; } = "INNER NAME";
}