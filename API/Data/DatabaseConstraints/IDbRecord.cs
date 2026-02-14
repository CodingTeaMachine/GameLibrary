namespace API.Data.DatabaseConstraints;

public interface IDbRecord
{
    public int Id { get; set; }
    
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

}