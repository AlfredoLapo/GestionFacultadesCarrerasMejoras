using System.ComponentModel.DataAnnotations;
using GestionFacultadesCarrerasIdentity.Data;

namespace GestionFacultadesCarrerasIdentity.Models
{
    public class PreinscripcionCarrera
    {
        public int Id { get; set; }
        public int CarreraId { get; set; }
        public Carrera? Carrera { get; set; }

        [Required]
        public string UsuarioId { get; set; } = string.Empty;
        public ApplicationUser? Usuario { get; set; }

        [Display(Name = "Fecha de solicitud")]
        public DateTime FechaSolicitud { get; set; }
        public string Estado { get; set; } = "Pendiente";
    }
}
