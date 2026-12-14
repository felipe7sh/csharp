using System.ComponentModel.DataAnnotations;

namespace jogosmvc.Models
{
    public class Usuario
    {
        [Key]
        public int id { get; set; }
        [Required(ErrorMessage = "O e-mail é obrigatorio")]
        [EmailAddress(ErrorMessage = "Informe e-mail valido")]
        [StringLength(150)]
        public string Email { get; set; }

        [Required(ErrorMessage = "A senha é obrigatorio")]
        [StringLength(100)]
        public string Senha { get; set; }
    }
}
