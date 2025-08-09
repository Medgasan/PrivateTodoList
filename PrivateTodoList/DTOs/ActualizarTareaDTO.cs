using System.ComponentModel.DataAnnotations;

namespace PrivateTodoList.DTOs
{
    public class ActualizarTareaDTO
    {
        [Required] public string Titulo { get; set; }
        public string? Descripcion { get; set; }
        public bool Completada { get; set; }
    }
}
