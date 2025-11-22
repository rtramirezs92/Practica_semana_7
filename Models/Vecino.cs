using System.ComponentModel.DataAnnotations;


namespace Practica_semana_7.Models
{
    public class Vecino
    {
        public int Id { get; set; }

        public int Identificacion { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [MinLength(3, ErrorMessage = "El nombre debe tener al menos 3 caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El email es obligatorio")]
        [EmailAddress(ErrorMessage = "Formato de email invalido")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "El año de publicación es obligatorio.")]
        [Range(1, 120, ErrorMessage = "La edad debe tener entre 1 y 120 años y tampoco numero negativo.")]
        public int Edad { get; set; }

        public string Apellidos { get; set; } = string.Empty;

        public int Telefono { get; set; }

        public string Genero { get; set; } = string.Empty;
    }
}
