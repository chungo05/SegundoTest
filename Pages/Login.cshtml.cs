using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;// esto es para el selectListItem o sea la lista deslplegable
using System.ComponentModel.DataAnnotations; // Necesario para [Required]
using SegundoTest.Data; // importa el contexto de la DataBase
using SegundoTest.Models; // importa el modelo de Usuario

// Asegúrate de que este 'namespace' sea el de tu proyecto
namespace SegundoTest.Pages
{
    public class LoginModel : PageModel
    {
        private readonly ApplicationDbContext _context; // el contexto de la Data Base

        // constructor para recibir la DataBase
        public LoginModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // propiedades

        // [BindProperty] le dice a ASP.NET: "Toma el valor del formulario
        // y ponlo en esta propiedad".
        [BindProperty]
        [Display(Name = "Usuario")]
        public int UsuarioIdSeleccionado { get; set; } // Recibe el ID del Dropwdown

        [BindProperty]
        [DataType(DataType.Password)]
        public String Clave { get; set; } //aqui recibe la clave 

        // Esta lista alimentará el dropdown. No es un BIndProperty
        // ¿Porque? por que solo la usamos para MOSTRAR datos
        public List<SelectListItem> OpcionesDeUsuario { get; set; }

        public String Mensaje { get; set; }

        // METODOS

        // OnGet es lo que se ejecuta cuando la página carga
        public void OnGet()
        {
            // Aqui se cargara la lista
            // 1.- COnsultamos la base de datos por todos los usuario
            // Funcionara hasta que tengamos la base de datos
            var usuarios = _context.Usuarios
                .OrderBy(u => u.NombreUsuario)
                .ToList();
            // 2.- Convertimos la lista de c# en una lista de HTML
            OpcionesDeUsuario = new List<SelectListItem>();
            foreach (var usuario in usuarios)
            {
                OpcionesDeUsuario.Add(new SelectListItem
                {
                    Value = usuario.Id.ToString(), // lo que se envia
                    Text = usuario.NombreUsuario // lo que se ve
                });
            }

        }

        // El OnPost se ejecuta cuando se ENVIA EL FORMULARIO
        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                // Si hay un error como una clave vacia, se recarga la pagina
                OnGet(); // OnGet recarga la lista
                return Page();
            }

            // Aqui se valida el LOGIN
            // Paso 1. Buscamos el usuario por el ID Seleccionado en el DropDown
            var usuario = _context.Usuarios
                .FristOrDefault(u => u.Id == UsuarioIdSeleccionado);

            // Paso 2. Verificacos si existe Y si la clave es correcta
            if (usuario != null && usuario.Clave == Clave)
            {
                // ÉXITO
                Mensaje = $"Bienvenido, {usuario.NombreUsuario}!";
                // AQUI IRIA LA REDIRECCIÓN
                // return RedirectToPage("/Index");
            }
            else
            {
                // Error
                Mensaje = "Usuario o clave incorrectos.";
            }

            // Paso 3 Recargamos la página para mozstrar el mensaje
            OnGet(); // volvemos a llamar onGet para recargar la lista
            return Page();

        }
    }
}




