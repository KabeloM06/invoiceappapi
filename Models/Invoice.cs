namespace InvoiceAppApi.Models;

public class Invoice
{
    public int Id { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string ClientCompany { get; set; } = string.Empty;
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public DateTime DueDate { get; set; }
    public string Status { get; set; } = "Pending"; // Pending, Sent, Paid, Overdue
    public decimal Total { get; set; }

    // Navigation property
    public ICollection<InvoiceItem> Items { get; set; } = new List<InvoiceItem>();
}
