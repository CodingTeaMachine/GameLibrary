namespace API.Data.DatabaseConstraints;

public interface ISoftDelete
{
    public DateTime? DeletedAt { get; set; }

    public bool IsDeleted { get; set; }
}