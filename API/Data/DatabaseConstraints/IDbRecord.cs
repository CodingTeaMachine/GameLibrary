namespace Backend.Data.DatabaseConstraints;

public interface IDbRecord
{
    public int Id { get; set; }
    
    public DateTime CreatedAt { get; set; }


}