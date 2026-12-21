namespace LibraryHub.Domain.Entities;
public class RolePermission
{
    public int RoleId { get; set; }
    public int MenuId { get; set; }
    public bool CanNew { get; set; }
    public bool CanModify { get; set; }
    public bool CanView { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool CanLock { get; set; }
    public bool CanUnlock { get; set; }
}