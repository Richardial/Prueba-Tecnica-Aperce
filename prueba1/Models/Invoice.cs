public class Invoice
{
    public int Id { get; set; }
    public string ClientName { get; set; } = null!;
    public decimal Amount { get; set; }
    public DateTime IssueDate { get; set; }
}
