namespace ConsoleApp1;

public abstract class DocumentBase : IDocument
{
    public required string Id { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? ModifiedAt { get; set; }
    public long Timestamp { get; set; }
}
