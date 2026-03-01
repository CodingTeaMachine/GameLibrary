namespace DbCommon.BaseModels;

public interface IDbRecord
{
    public long Id { get; set; }
    
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

}