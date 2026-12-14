using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace jogosmvc.Models
{
    public class Jogo
    {
        [Key]
        public int id { get; set; }

        [Required(ErrorMessage = "Informe o nome do jogo")]
        [StringLength(100)]
        public string nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe a plataforma")]
        [StringLength(20)]
        public string plataforma { get; set; } = string.Empty;

        [StringLength(500)]
        public string? imagemUrl { get; set; }


        [Range(0.01, 10000.0, ErrorMessage = "Informe um tamanho maior que zero")]
        public decimal tamanhoGb { get; set; }

        [Required(ErrorMessage = "Selecione o gênero")]
        [StringLength(50)]
        public string genero { get; set; } = string.Empty;

        [NotMapped]
        public IFormFile? ImagemArquivo { get; set; }
    }
}
