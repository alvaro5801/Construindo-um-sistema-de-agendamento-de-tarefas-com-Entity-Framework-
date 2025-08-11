using GerenciadorDeTarefasMonolito.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// --- Início da Configuração ---

// 1. Adiciona os controllers ao container de serviços.
builder.Services.AddControllers();

// 2. Pega a string de conexão do arquivo appsettings.json.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// 3. Adiciona o TarefaContext ao sistema de injeção de dependência.
//    Isso permite que o contexto do banco de dados seja usado nos controllers.
builder.Services.AddDbContext<TarefaContext>(options =>
    options.UseSqlServer(connectionString));

// Adiciona os serviços necessários para o Swagger/OpenAPI.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// --- Fim da Configuração ---

var app = builder.Build();

// Configura o pipeline de requisições HTTP.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

// Mapeia as rotas para os controllers que criamos (como o TarefasController).
app.MapControllers();

app.Run();