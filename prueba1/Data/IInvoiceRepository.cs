public interface IInvoiceRepository
{
    Task<int> CreateAsync(CreateInvoiceDto dto);
    Task<Invoice?> GetByIdAsync(int id);
    Task<List<Invoice>> SearchByClientAsync(string clientName);
}
