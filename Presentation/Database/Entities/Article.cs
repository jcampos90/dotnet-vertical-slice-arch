namespace Presentation.Entities;

public class Article
{
    public int Id { get; set; }
    public string  Title { get; set; }
    public string Content { get; set; }
    public List<string> Tags { get; set; } = new();
    public DateTime PublishDate { get; set; }
    
}