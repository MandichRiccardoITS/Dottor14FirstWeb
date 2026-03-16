namespace Dottor14FirstWeb.Models;

public class Actor
{
    public int Id { get; set; }
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public DateTime LastUpdate { get; set; }

    public override string ToString()
    {
        return $"{Id.ToString("D3")} | {FirstName} {LastName}";
    }
}