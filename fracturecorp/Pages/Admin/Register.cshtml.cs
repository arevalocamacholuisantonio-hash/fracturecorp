using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

using FractureCorp.Data;
using FractureCorp.Services;

namespace FractureCorp.Pages.Admin
{
    
    public class RegisterModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly IPasswordHasher _passwordHasher;

        public RegisterModel(ApplicationDbContext context, IPasswordHasher passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        [BindProperty]
        public RegisterInput Input { get; set; } = new();

        public List<Role> RolesDisponibles { get; set; } = new();

        public List<UsuarioDto> ListaUsuarios { get; set; } = new();

        public class RegisterInput
        {
            public string NombreUsuario { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
            public string ConfirmPassword { get; set; } = string.Empty;
            public int ID_Rol { get; set; }
        }

        public class UsuarioDto
        {
            public int ID_Usuario { get; set; }
            public string Nombre_Usuario { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string Nombre_Rol { get; set; } = string.Empty;
            public bool Activo { get; set; }
        }

        private bool EsAdmin()
        {
            var rol = User.FindFirst(ClaimTypes.Role)?.Value ?? "";
            return rol.Equals("Administrador", StringComparison.OrdinalIgnoreCase);
        }

        private static List<string> ValidarComplejidad(string pwd)
        {
            var errores = new List<string>();
            if (string.IsNullOrEmpty(pwd)) { errores.Add("La contraseña es obligatoria."); return errores; }
            if (pwd.Length < 8) errores.Add("Mínimo 8 caracteres.");
            if (!Regex.IsMatch(pwd, "[A-Z]")) errores.Add("Al menos 1 letra MAYÚSCULA.");
            if (!Regex.IsMatch(pwd, "[a-z]")) errores.Add("Al menos 1 letra minúscula.");
            if (Regex.Matches(pwd, @"\d").Count < 5) errores.Add("Al menos 5 NÚMEROS.");
            if (!Regex.IsMatch(pwd, @"[^A-Za-z0-9]")) errores.Add("Al menos 1 carácter especial (ej: ! @ # $ % & *).");
            return errores;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            RolesDisponibles = await _context.Roles.ToListAsync();
            await CargarListaUsuarios();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!EsAdmin() && await _context.Usuarios.AnyAsync()) return RedirectToPage("/Dashboard"); RolesDisponibles = await _context.Roles.ToListAsync();

            if (!ModelState.IsValid)
            {
                await CargarListaUsuarios();
                return Page();
            }

            if (Input.Password != Input.ConfirmPassword)
            {
                ModelState.AddModelError(string.Empty, "Las contraseñas no coinciden.");
                await CargarListaUsuarios();
                return Page();
            }

            foreach (var e in ValidarComplejidad(Input.Password))
                ModelState.AddModelError(string.Empty, e);

            if (!ModelState.IsValid)
            {
                await CargarListaUsuarios();
                return Page();
            }

            var existeEmail = await _context.Usuarios.AnyAsync(u => u.Email == Input.Email);
            if (existeEmail)
            {
                ModelState.AddModelError(string.Empty, "El correo electrónico ya se encuentra registrado.");
                await CargarListaUsuarios();
                return Page();
            }

            var nuevoUsuario = new Usuario
            {
                Nombre_Usuario = Input.NombreUsuario,
                Email = Input.Email,
                Contrasena_Hash = _passwordHasher.HashPassword(Input.Password),
                ID_Rol = Input.ID_Rol,
                Activo = true
            };

            _context.Usuarios.Add(nuevoUsuario);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Usuario registrado correctamente.";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostEliminarAsync(int id)
        {
            if (!EsAdmin()) return RedirectToPage("/Dashboard");

            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario != null)
            {
                var currentUserId = await _context.Usuarios
                    .Where(u => u.Email == User.Identity!.Name || u.Nombre_Usuario == User.Identity!.Name)
                    .Select(u => u.ID_Usuario)
                    .FirstOrDefaultAsync();

                if (usuario.ID_Usuario == currentUserId)
                {
                    TempData["ErrorMessage"] = "No puedes eliminar tu propia cuenta activa.";
                }
                else
                {
                    _context.Usuarios.Remove(usuario);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = $"El usuario '{usuario.Nombre_Usuario}' fue eliminado correctamente.";
                }
            }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostCambiarPasswordAsync(int id, string nuevaPassword)
        {
            if (!EsAdmin()) return RedirectToPage("/Dashboard");

            var errores = ValidarComplejidad(nuevaPassword);
            if (errores.Any())
            {
                TempData["ErrorMessage"] = "La nueva contraseña no cumple los requisitos: " + string.Join(" | ", errores);
                return RedirectToPage();
            }

            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario != null)
            {
                usuario.Contrasena_Hash = _passwordHasher.HashPassword(nuevaPassword);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"La contraseña de '{usuario.Nombre_Usuario}' se actualizó correctamente.";
            }
            return RedirectToPage();
        }

        private async Task CargarListaUsuarios()
        {
            ListaUsuarios = await _context.Usuarios
                .Include(u => u.Rol)
                .Select(u => new UsuarioDto
                {
                    ID_Usuario = u.ID_Usuario,
                    Nombre_Usuario = u.Nombre_Usuario,
                    Email = u.Email,
                    Nombre_Rol = u.Rol != null ? u.Rol.Nombre_Rol : "Sin rol",
                    Activo = u.Activo
                })
                .OrderByDescending(u => u.ID_Usuario)
                .ToListAsync();
        }
    }
}