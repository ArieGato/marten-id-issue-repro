namespace ConsoleApp1;

public interface IDocument
{
    string Id { get; }
    long Timestamp { get; set; }
    DateTime? CreatedAt { get; set; }
    DateTime? ModifiedAt { get; set; }
}
