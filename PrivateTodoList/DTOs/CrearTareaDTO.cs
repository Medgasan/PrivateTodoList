using System.ComponentModel.DataAnnotations;

namespace PrivateTodoList.DTOs
{
    public class CrearTareaDTO
    {
        [Required] public string Titulo { get; set; }
        public string? Descripcion { get; set; }
    }
}
