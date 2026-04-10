public class IssuedBook {
    public int Id { get; set; }
    public int BookId { get; set; }
    public int UserId { get; set; }
    public DateTime IssueDate { get; set; }
    public DateTime ReturnDate { get; set; }
}
