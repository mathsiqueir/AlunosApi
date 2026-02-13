using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AlunosApi.Models
{
    public class Aluno
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(80, ErrorMessage = "digite seu nome")]
        public string? Nome { get; set; }
        [Required]
        [EmailAddress]
        [StringLength(80, ErrorMessage = "digite seu email")]
        public string? Email { get; set; }
        [Required]
        [Range(1, 20, ErrorMessage = "digite uma idade válida")]
        public int Idade { get; set; }
        [Required]
        public int TurmaId { get; set; }

        [Required]
        [ForeignKey("TurmaId")]
        public Turma? Turma { get; set; }
    }
}
