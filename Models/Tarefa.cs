// GerenciadorDeTarefasMonolito/Models/Tarefa.cs

using System.ComponentModel.DataAnnotations;

namespace GerenciadorDeTarefasMonolito.Models
{
    public class Tarefa
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Titulo { get; set; } = string.Empty; // Correção aqui

        public string? Descricao { get; set; }

        public DateTime DataCriacao { get; set; }
        
        public DateTime? DataConclusao { get; set; }

        public bool Concluida { get; set; }
    }
}