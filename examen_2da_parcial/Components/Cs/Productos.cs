using System.ComponentModel.DataAnnotations;

namespace examen_2da_parcial.Components.Cs
{
    public class Productos
    {
        [Required(ErrorMessage = "El inventario es obligatorio")]
        [Range(0, 1000, ErrorMessage = "El inventario debe estar entre 0 y 1000")]
        public int? Iventario { get; set; }
        [Required(ErrorMessage = "El nombre del producto es obligatorio")]
        [MaxLength(20, ErrorMessage = "El nombre no puede exceder 20 caracteres")]
        [MinLength(2, ErrorMessage = "El nombre debe tener al menos 2 caracteres")]
        public string? Nombre { get; set; }
        [Required(ErrorMessage = "El departamento es obligatorio")]
        [MaxLength(50, ErrorMessage = "El departamento no puede exceder 50 caracteres")]
        public string? Departamento { get; set; }
    }
}
