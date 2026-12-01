using Npgsql;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", () => {return "working";});


app.MapGet("/clientes", async (IConfiguration config) =>{
    var connectionString = config.GetConnectionString("Padrao");

    var clientes = new List<object>();


    await using var conexao = new NpgsqlConnection(connectionString);
    await conexao.OpenAsync();

    await using var comando = new NpgsqlCommand("SELECT * FROM clientes", conexao);

    await using var leitor = await comando.ExecuteReaderAsync();
    while (await leitor.ReadAsync())
    {
        clientes.Add(new
        {
            Id = leitor.GetInt32(0),
            Nome = leitor.GetString(1),
            rua = leitor.GetString(2),
            cep = leitor.GetString(3),
        });
    }
    return clientes;
});

app.MapPost("/clientes", async (IConfiguration config, Cliente cliente) => {
    var connectionString = config.GetConnectionString("Padrao");

    await using var conexao = new NpgsqlConnection(connectionString);
    await conexao.OpenAsync();

    await using var comando = new NpgsqlCommand("INSERT INTO clientes (nome, rua, cep) VALUES (@nome, @rua, @cep)", conexao);
    comando.Parameters.AddWithValue("@nome", cliente.Nome);
    comando.Parameters.AddWithValue("@rua", cliente.rua);
    comando.Parameters.AddWithValue("@cep", cliente.cep);

    await comando.ExecuteNonQueryAsync();

    return Results.Created($"/clientes/{cliente.Nome}", cliente);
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