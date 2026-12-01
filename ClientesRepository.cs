using Npgsql;



public class ClientesRepository
{
    private readonly string _connectionString;

    public ClientesRepository(IConfiguration config)
    {
        _connectionString = config.GetConnectionString("Padrao")!;
    }

    public async Task<List<Cliente>> ListarClientes()
    {
        var clientes = new List<Cliente>();

        await using var conexao = new NpgsqlConnection(_connectionString);
        await conexao.OpenAsync();

        await using var comando = new NpgsqlCommand(
            "SELECT * FROM clientes ORDER BY id", conexao);

        await using var leitor = await comando.ExecuteReaderAsync();

        while (await leitor.ReadAsync())
        {
            clientes.Add(new Cliente
            {
                Id = leitor.GetInt32(0),
                Nome = leitor.GetString(1),
                Rua = leitor.GetString(2),
                Cep = leitor.IsDBNull(3) ? null : leitor.GetString(3)
            });
        }

        return clientes;
    }
}