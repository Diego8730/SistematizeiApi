var builder = WebApplication.CreateBuilder(args); // prepara a API
var app = builder.Build(); // monta a API

// Lista de clientes em memória, os mesmos 4 do seu banco SISTEMATIZEI
var clientes = new List<Cliente>
{
    new Cliente { Id = 1, Nome = "Maria Silva", Email = "maria.silva@email.com" },
    new Cliente { Id = 2, Nome = "João Santos", Email = "joao@email.com" },
    new Cliente { Id = 3, Nome = "Ana Costa", Email = "ana@email.com" },
    new Cliente { Id = 4, Nome = "Carlos Lima", Email = "carlos@email.com" }
};

// Endpoint GET: quando alguém acessa /clientes, devolve a lista
app.MapGet("/clientes", () => clientes);

// Endpoint POST: recebe um cliente novo e adiciona na lista
app.MapPost("/clientes", (Cliente novo) =>
{
    novo.Id = clientes.Count + 1; // gera o próximo Id, igual ao IDENTITY do banco
    clientes.Add(novo); // adiciona na lista
    return Results.Created($"/clientes/{novo.Id}", novo); // responde "criado"
});

// Endpoint PUT: edita o cliente do Id informado no endereço
app.MapPut("/clientes/{id}", (int id, Cliente editado) =>
{
    var cliente = clientes.FirstOrDefault(c => c.Id == id); // procura pelo Id
    if (cliente == null) return Results.NotFound(); // não achou, responde 404
    cliente.Nome = editado.Nome; // atualiza o nome
    cliente.Email = editado.Email; // atualiza o email
    return Results.Ok(cliente); // devolve o cliente editado
});

// Endpoint DELETE: apaga o cliente do Id informado no endereço
app.MapDelete("/clientes/{id}", (int id) =>
{
    var cliente = clientes.FirstOrDefault(c => c.Id == id); // procura pelo Id
    if (cliente == null) return Results.NotFound(); // não achou, responde 404
    clientes.Remove(cliente); // remove da lista
    return Results.NoContent(); // responde que apagou, sem conteúdo
});


app.Run(); // liga a API

// A mesma classe Cliente do TreinoCSharp, sempre no final do arquivo
class Cliente
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string Email { get; set; } = "";
}