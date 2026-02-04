using System.Data;
using Microsoft.Data.SqlClient;

public class InvoiceRepository : IInvoiceRepository
{
    private readonly string _connectionString;

    public InvoiceRepository(IConfiguration config)
    {
        _connectionString = config.GetConnectionString("DefaultConnection");
    }

    public async Task<int> CreateAsync(CreateInvoiceDto dto)
    {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("sp_CreateInvoice", conn);

        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@ClientName", dto.ClientName);
        cmd.Parameters.AddWithValue("@Amount", dto.Amount);
        cmd.Parameters.AddWithValue("@IssueDate", dto.IssueDate);

        await conn.OpenAsync();
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    public async Task<Invoice?> GetByIdAsync(int id)
    {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("sp_GetInvoiceById", conn);

        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Id", id);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();

        if (!reader.Read()) return null;

        return new Invoice
        {
            Id = reader.GetInt32(0),
            ClientName = reader.GetString(1),
            Amount = reader.GetDecimal(2),
            IssueDate = reader.GetDateTime(3)
        };
    }

    public async Task<List<Invoice>> SearchByClientAsync(string clientName)
    {
        var list = new List<Invoice>();

        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("sp_SearchInvoicesByClient", conn);

        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@ClientName", clientName);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();

        while (reader.Read())
        {
            list.Add(new Invoice
            {
                Id = reader.GetInt32(0),
                ClientName = reader.GetString(1),
                Amount = reader.GetDecimal(2),
                IssueDate = reader.GetDateTime(3)
            });
        }

        return list;
    }
}
