using System.ComponentModel.DataAnnotations;

namespace PrivateTodoList.Models
{
    public class Tarea
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Titulo { get; set; }
        public string? Descripcion { get; set; }
        public bool Completada { get; set; } = false;
    }
}
