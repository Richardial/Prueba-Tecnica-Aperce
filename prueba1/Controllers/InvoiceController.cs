using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Data.SqlClient;

[Authorize]
[ApiController]
[Route("invoice")]
public class InvoiceController : ControllerBase
{
    private readonly IInvoiceRepository _repo;

    public InvoiceController(IInvoiceRepository repo)
    {
        _repo = repo;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateInvoiceDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var id = await _repo.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var invoice = await _repo.GetByIdAsync(id);
        if (invoice == null)
            return NotFound(new { message = "Factura no encontrada" });

        return Ok(invoice);
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string client)
    {
        if (string.IsNullOrWhiteSpace(client))
            return BadRequest("El nombre del cliente es requerido");

        var invoices = await _repo.SearchByClientAsync(client);
        return Ok(invoices);
    }
}
