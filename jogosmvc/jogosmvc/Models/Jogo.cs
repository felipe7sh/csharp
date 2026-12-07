using System.ComponentModel.DataAnnotations;

namespace jogosmvc.Models
{
    public class Jogo
    {
        [Key]
        public int id { get; set; }
        [Required(ErrorMessage = "O Nome é obrigatorio")]
        [StringLength(100)]
        public string nome { get; set; }

        [Required(ErrorMessage = "A Plataforma é obrigatoria")]
        [StringLength(20)]
        public string plataforma { get; set; }
    }
}
