using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InvoiceAppApi.Data;
using InvoiceAppApi.Models;

namespace InvoiceAppApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InvoicesController : ControllerBase
{
    private readonly InvoiceDbContext _context;
    private readonly ILogger<InvoicesController> _logger;

    public InvoicesController(InvoiceDbContext context, ILogger<InvoicesController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Get all invoices with their items
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Invoice>>> GetInvoices()
    {
        _logger.LogInformation("Getting all invoices");
        var invoices = await _context.Invoices
            .Include(i => i.Items)
            .ToListAsync();
        return Ok(invoices);
    }

    /// <summary>
    /// Get a specific invoice by ID with its items
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Invoice>> GetInvoice(int id)
    {
        _logger.LogInformation("Getting invoice with ID: {InvoiceId}", id);
        var invoice = await _context.Invoices
            .Include(i => i.Items)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (invoice == null)
        {
            _logger.LogWarning("Invoice with ID {InvoiceId} not found", id);
            return NotFound();
        }

        return Ok(invoice);
    }

    /// <summary>
    /// Create a new invoice
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Invoice>> CreateInvoice(Invoice invoice)
    {
        _logger.LogInformation("Creating new invoice: {InvoiceNumber}", invoice.InvoiceNumber);

        _context.Invoices.Add(invoice);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetInvoice), new { id = invoice.Id }, invoice);
    }

    /// <summary>
    /// Update an existing invoice
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateInvoice(int id, Invoice invoice)
    {
        if (id != invoice.Id)
        {
            _logger.LogWarning("Invoice ID mismatch. Route ID: {RouteId}, Invoice ID: {InvoiceId}", id, invoice.Id);
            return BadRequest();
        }

        _context.Entry(invoice).State = EntityState.Modified;

        try
        {
            _logger.LogInformation("Updating invoice with ID: {InvoiceId}", id);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!InvoiceExists(id))
            {
                _logger.LogWarning("Invoice with ID {InvoiceId} not found for update", id);
                return NotFound();
            }
            throw;
        }

        return NoContent();
    }

    /// <summary>
    /// Delete an invoice and its items
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteInvoice(int id)
    {
        _logger.LogInformation("Deleting invoice with ID: {InvoiceId}", id);

        var invoice = await _context.Invoices.FindAsync(id);
        if (invoice == null)
        {
            _logger.LogWarning("Invoice with ID {InvoiceId} not found for deletion", id);
            return NotFound();
        }

        _context.Invoices.Remove(invoice);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// Add an item to an invoice
    /// </summary>
    [HttpPost("{invoiceId}/items")]
    public async Task<ActionResult<InvoiceItem>> AddInvoiceItem(int invoiceId, InvoiceItem item)
    {
        _logger.LogInformation("Adding item to invoice with ID: {InvoiceId}", invoiceId);

        var invoice = await _context.Invoices.FindAsync(invoiceId);
        if (invoice == null)
        {
            _logger.LogWarning("Invoice with ID {InvoiceId} not found", invoiceId);
            return NotFound();
        }

        item.InvoiceId = invoiceId;
        _context.InvoiceItems.Add(item);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetInvoice), new { id = invoiceId }, item);
    }

    /// <summary>
    /// Update an invoice item
    /// </summary>
    [HttpPut("items/{itemId}")]
    public async Task<IActionResult> UpdateInvoiceItem(int itemId, InvoiceItem item)
    {
        if (itemId != item.Id)
        {
            _logger.LogWarning("Item ID mismatch. Route ID: {RouteId}, Item ID: {ItemId}", itemId, item.Id);
            return BadRequest();
        }

        _context.Entry(item).State = EntityState.Modified;

        try
        {
            _logger.LogInformation("Updating invoice item with ID: {ItemId}", itemId);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!InvoiceItemExists(itemId))
            {
                _logger.LogWarning("Invoice item with ID {ItemId} not found for update", itemId);
                return NotFound();
            }
            throw;
        }

        return NoContent();
    }

    /// <summary>
    /// Delete an invoice item
    /// </summary>
    [HttpDelete("items/{itemId}")]
    public async Task<IActionResult> DeleteInvoiceItem(int itemId)
    {
        _logger.LogInformation("Deleting invoice item with ID: {ItemId}", itemId);

        var item = await _context.InvoiceItems.FindAsync(itemId);
        if (item == null)
        {
            _logger.LogWarning("Invoice item with ID {ItemId} not found for deletion", itemId);
            return NotFound();
        }

        _context.InvoiceItems.Remove(item);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool InvoiceExists(int id)
    {
        return _context.Invoices.Any(e => e.Id == id);
    }

    private bool InvoiceItemExists(int id)
    {
        return _context.InvoiceItems.Any(e => e.Id == id);
    }
}
