using System.ComponentModel.DataAnnotations;

namespace SegundoTest.Models
{
    public class Usuario
    {
    [Key] // esto es lo equivalente a primary Key
    public int ID { get; set; } // ID CON PRIMARY KEY
    
    public String NombreUsuario { get; set; } // NombreDeUsuario 
    public String Clave { get; set; } // en un proyecto real la clave no se guarda asi NUNCA
    }
}