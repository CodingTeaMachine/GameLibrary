namespace API.Data.BaseDbEntities;

public interface ISoftDelete
{
    public DateTime? DeletedAt { get; set; }

    public bool IsDeleted { get; set; }
}