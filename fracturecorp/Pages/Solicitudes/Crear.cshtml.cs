using FractureCorp.Modelos;
using FractureCorp.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace FractureCorp.Pages.Solicitudes
{
    [Authorize]
    public class CrearModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CrearModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public string NombreUsuario { get; set; } = string.Empty;

        [BindProperty]
        public SolicitudMaterial Solicitud { get; set; } = new();

        private bool TieneAcceso()
        {
            var rol = User.FindFirst(ClaimTypes.Role)?.Value ?? "";
            return rol.Equals("Administrador", StringComparison.OrdinalIgnoreCase)
                || rol.Equals("Calidad", StringComparison.OrdinalIgnoreCase)
                || rol.Equals("Comercial", StringComparison.OrdinalIgnoreCase);
        }

        public IActionResult OnGet()
        {
            if (!TieneAcceso()) return RedirectToPage("/Dashboard");
            NombreUsuario = User.Identity?.Name ?? "Usuario";

            Solicitud.NumeroSolicitud = GenerarNumeroSolicitud();
            Solicitud.FechaSolicitud = DateTime.Today;
            Solicitud.HoraSolicitud = DateTime.Now.TimeOfDay;
            Solicitud.Estado = "Pendiente";

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!TieneAcceso()) return RedirectToPage("/Dashboard");
            NombreUsuario = User.Identity?.Name ?? "Usuario"; Solicitud.HoraSolicitud = DateTime.Now.TimeOfDay;

            if (!ModelState.IsValid)
            {
                return Page();
            }

            Solicitud.NumeroSolicitud = GenerarNumeroSolicitud();
            Solicitud.Estado = "Pendiente";

            _context.SolicitudesMaterial.Add(Solicitud);
            await _context.SaveChangesAsync();

            TempData["Exito"] = $"Solicitud {Solicitud.NumeroSolicitud} enviada a Programaciones.";
            return RedirectToPage("/Dashboard");
        }

        private string GenerarNumeroSolicitud()
        {
            var maxId = _context.SolicitudesMaterial.Max(s => (int?)s.ID_SolicitudMaterial) ?? 0;
            string numero;
            do
            {
                maxId++;
                numero = $"SOL-{DateTime.Now:yyyyMMdd}-{maxId:D4}";
            }
            while (_context.SolicitudesMaterial.Any(s => s.NumeroSolicitud == numero));
            return numero;
        }

        public JsonResult OnGetBuscarMaterial(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto) || texto.Length < 2)
                return new JsonResult(new object[0]);

            var resultados = _context.Productos
                .Where(p => p.Descripcion != null && p.Descripcion.Contains(texto))
                .Take(50)                                 
                .ToList()                                
                .OrderBy(p => p.Descripcion.StartsWith(texto, StringComparison.OrdinalIgnoreCase) ? 0 : 1)
                .ThenBy(p => p.Descripcion)
                .Take(10)  
                .Select(p => new
                {
                    codigo = p.Codigo_Fix,
                    referencia = p.Referencia,
                    descripcion = p.Descripcion
                })
                .ToList();

            return new JsonResult(resultados);
        }



    }
}