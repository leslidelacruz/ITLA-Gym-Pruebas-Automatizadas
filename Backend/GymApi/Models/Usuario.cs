using System.ComponentModel.DataAnnotations;

namespace GymApi.Models;

public class Usuario : IEntidad
{
    public int Id { get; set; }

    [Required, StringLength(30)]
    public string NombreUsuario { get; set; }

    [Required]
    public string ClaveHash { get; set; }
}
