namespace API.Data.DatabaseConstraints;

public abstract class BaseEntity : IDbRecord, ISoftDelete
{
	public int Id { get; set; }
	public DateTime CreatedAt { get; set; }
	public DateTime UpdatedAt { get; set; }
	public DateTime? DeletedAt { get; set; }
	public bool IsDeleted { get; set; }
}