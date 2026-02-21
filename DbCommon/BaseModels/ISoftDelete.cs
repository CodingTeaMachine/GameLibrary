namespace DbCommon.BaseModels;

public interface ISoftDelete
{
    public DateTime? DeletedAt { get; set; }

    public bool IsDeleted { get; set; }
}