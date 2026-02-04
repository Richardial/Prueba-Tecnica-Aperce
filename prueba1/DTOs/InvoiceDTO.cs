using System.ComponentModel.DataAnnotations;

public class CreateInvoiceDto
{
    [Required]
    public string ClientName { get; set; } = null!;

    [Range(0.01, double.MaxValue)]
    public decimal Amount { get; set; }

    [Required]
    public DateTime IssueDate { get; set; }
}
