using System.ComponentModel.DataAnnotations;

namespace AlunosApi.Models
{
    public class Turma
    {
        [Key]
        public int Id { get; set; }
        public string? Nome { get; set; }
        
        public ICollection<Aluno>? Alunos { get; set; }  
    }
}
