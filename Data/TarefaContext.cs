// GerenciadorDeTarefasMonolito/Data/TarefaContext.cs

using GerenciadorDeTarefasMonolito.Models;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorDeTarefasMonolito.Data
{
    public class TarefaContext : DbContext
    {
        public TarefaContext(DbContextOptions<TarefaContext> options) : base(options)
        {
        }

        public DbSet<Tarefa> Tarefas { get; set; }
    }
}