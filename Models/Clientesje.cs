using System.ComponentModel.DataAnnotations;

namespace Semana3Tarea1.Models
{
    public class Clientesje
    {
        [Key]
        public int ClienteId { get; set; }

        [Required(ErrorMessage = "Campo requerido")]
        [StringLength(100)]
        [Display(Name = "Nombre Completo")]
        public string Nombre { get; set; } = string.Empty;  

        [Required(ErrorMessage = "Campo requerido")]
        [StringLength(100)]
        [Display(Name = "Apellido Paterno")]
        public string Apellido1 { get; set; } = string.Empty;  

        [Required(ErrorMessage = "Campo requerido")]
        [StringLength(100)]
        [Display(Name = "Apellido Materno")]
        public string Apellido2 { get; set; } = string.Empty;  

        [Required(ErrorMessage = "Campo requerido")]
        [StringLength(10)]
        [Display(Name = "Número de Cedula")]
        public string Cedula { get; set; } = string.Empty;  

        [Required(ErrorMessage = "Campo requerido")]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;  

        [Required(ErrorMessage = "Campo requerido")]
        [StringLength(15)]
        [Display(Name = "Teléfono")]
        public string Telefono { get; set; } = string.Empty;  

        [Required(ErrorMessage = "Campo requerido")]
        [StringLength(200)]
        public string Direccion { get; set; } = string.Empty;  

        [Required(ErrorMessage = "Campo requerido")]
        public DateTime FechaNacimiento { get; set; }

        [Required(ErrorMessage = "Campo requerido")]
        [StringLength(50)]
        public string Ciudad { get; set; } = string.Empty;  

        [Required(ErrorMessage = "Campo requerido")]
        [StringLength(50)]
        public string Provincia { get; set; } = string.Empty;  

        [Required(ErrorMessage = "Campo requerido")]
        [StringLength(50)]
        public string Pais { get; set; } = string.Empty;  
    }
}
