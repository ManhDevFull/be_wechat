namespace UserService.Models.Entity;

public class User
{
    public Guid _id { get; set; }
    public string name { get; set; } = default!;
    public string email { get; set; } = default!;
    public string phone { get; set; } = default!;
    public string password_hash { get; set; } = default!;
    public string? avatar_url { get; set; }
    public DateTime created_at { get; set; }
}
