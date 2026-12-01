using Npgsql;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddScoped<ClientesRepository>();

var app = builder.Build();




app.MapGet("/", () => {return "working";});

app.MapGet("/clientes", async (ClientesRepository repo) =>await repo.ListarClientes());

 app.MapPost("/clientes", async (Cliente cliente, ClientesRepository repo) =>
    {
        await repo.AdicionarCliente(cliente);
        return Results.Created($"/clientes/{cliente.Id}", cliente);
    });



app.MapGet("/produtos", async (IConfiguration config) => {
    var connectionString = config.GetConnectionString("Padrao");
    // Aqui você poderia usar o Npgsql para se conectar ao PostgreSQL e buscar os produtos
    var produtos = new List<Object>();

    await using var conexao = new NpgsqlConnection(connectionString);
    await conexao.OpenAsync();

    await using var comando = new NpgsqlCommand("SELECT * FROM produtos", conexao);

    await using var leitor = await comando.ExecuteReaderAsync();
    while (await leitor.ReadAsync())
    {
        produtos.Add(new
        {
            Id = leitor.GetInt32(0),
            Nome = leitor.GetString(1),
            Preco = leitor.GetDecimal(2),
            Quantidade = leitor.GetInt32(3)
        });
    }
    return produtos;
});




app.Run();