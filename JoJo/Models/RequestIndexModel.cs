namespace JoJo.Models;

public class RequestIndexModel
{
    public string? SearchString { get; set; }
    public int Page { get; set; } = 1;
}