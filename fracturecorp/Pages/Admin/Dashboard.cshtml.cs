using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Security.Claims;

namespace FractureCorp.Pages.Admin
{
    [Authorize]
    public class DashboardModel : PageModel
    {
        public string NombreUsuario { get; set; } = string.Empty;
        public string RolUsuario { get; set; } = string.Empty;

        public IActionResult OnGet()
        {
            NombreUsuario = User.Identity?.Name ?? "Usuario";
            RolUsuario = User.FindFirst(ClaimTypes.Role)?.Value ?? "Sin Rol";

            if (!RolUsuario.Equals("Administrador", StringComparison.OrdinalIgnoreCase))
                return RedirectToPage("/Dashboard");

            return Page();
        }
    }
}