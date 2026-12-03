using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FractureCorp.Data;

namespace FractureCorp.Pages.Admin.Database
{
    public class ReferenciasModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public ReferenciasModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Producto Nuevo { get; set; } = new();

        [BindProperty]
        public string? CodigoOriginal { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? Busqueda { get; set; }

        public bool Editando { get; set; }
        public List<Producto> Lista { get; set; } = new();

        public async Task OnGetAsync(string? editar = null)
        {
            var query = _context.Productos.AsQueryable();

            if (!string.IsNullOrWhiteSpace(Busqueda))
            {
                var texto = Busqueda.Trim();
                query = query.Where(p =>
                    p.Codigo_Fix.Contains(texto) ||
                    p.Referencia.Contains(texto) ||
                    (p.Descripcion != null && p.Descripcion.Contains(texto)));
            }

            Lista = await query.OrderBy(p => p.Codigo_Fix).ToListAsync();

            if (!string.IsNullOrWhiteSpace(editar))
            {
                var existente = await _context.Productos
                    .FirstOrDefaultAsync(p => p.Codigo_Fix == editar);

                if (existente != null)
                {
                    Nuevo = existente;
                    CodigoOriginal = existente.Codigo_Fix;
                    Editando = true;
                }
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await OnGetAsync();
                return Page();
            }

            string mensajeOk;

            try
            {
                if (string.IsNullOrWhiteSpace(CodigoOriginal))
                {
                    var existe = await _context.Productos
                        .AnyAsync(p => p.Codigo_Fix == Nuevo.Codigo_Fix);

                    if (existe)
                    {
                        ModelState.AddModelError("", $"Ya existe una referencia con el código '{Nuevo.Codigo_Fix}'.");
                        await OnGetAsync();
                        return Page();
                    }

                    _context.Productos.Add(Nuevo);
                    mensajeOk = $"Referencia '{Nuevo.Codigo_Fix}' creada correctamente.";
                }
                else
                {
                    var existente = await _context.Productos
                        .FirstOrDefaultAsync(p => p.Codigo_Fix == CodigoOriginal);

                    if (existente == null)
                    {
                        TempData["ErrorMessage"] = "La referencia que intentas editar ya no existe en la base de datos.";
                        return RedirectToPage();
                    }

                    existente.Codigo_Fix = Nuevo.Codigo_Fix;
                    existente.Referencia = Nuevo.Referencia;
                    existente.Descripcion = Nuevo.Descripcion;
                    existente.Nombre_Generico = Nuevo.Nombre_Generico;
                    existente.Fabricante = Nuevo.Fabricante;
                    existente.Registro_Invima = Nuevo.Registro_Invima;
                    existente.Pais_Origen = Nuevo.Pais_Origen;
                    existente.Clasificacion_Riesgo = Nuevo.Clasificacion_Riesgo;
                    existente.Tipo_Producto = Nuevo.Tipo_Producto;
                    existente.Fecha_Vencimiento_Invima = Nuevo.Fecha_Vencimiento_Invima;
                    existente.NombreRegSanitario = Nuevo.NombreRegSanitario;
                    existente.Provedor = Nuevo.Provedor;
                    existente.LineaNegocio = Nuevo.LineaNegocio;
                    existente.Iva = Nuevo.Iva;
                    existente.TipoIva = Nuevo.TipoIva;
                    existente.Pos = Nuevo.Pos;
                    existente.UnidadMedida = Nuevo.UnidadMedida;
                    existente.UnidadVenta = Nuevo.UnidadVenta;
                    existente.CantEmpaque = Nuevo.CantEmpaque;
                    existente.Peso = Nuevo.Peso;
                    existente.Presentacion = Nuevo.Presentacion;
                    existente.Marca = Nuevo.Marca;
                    existente.Especialidad = Nuevo.Especialidad;
                    existente.Material = Nuevo.Material;
                    existente.Calibre = Nuevo.Calibre;
                    existente.DireccionProveedor = Nuevo.DireccionProveedor;

                    mensajeOk = $"Referencia '{Nuevo.Codigo_Fix}' actualizada correctamente.";
                }

                await _context.SaveChangesAsync();
                TempData["OkMessage"] = mensajeOk;
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error al guardar: {ex.Message}";
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostEliminarAsync(string codigo)
        {
            try
            {
                var aEliminar = await _context.Productos
                    .FirstOrDefaultAsync(p => p.Codigo_Fix == codigo);

                if (aEliminar == null)
                {
                    TempData["ErrorMessage"] = $"No se encontró la referencia '{codigo}'.";
                    return RedirectToPage();
                }

                _context.Productos.Remove(aEliminar);
                await _context.SaveChangesAsync();
                TempData["OkMessage"] = $"Referencia '{codigo}' eliminada correctamente.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error al eliminar: {ex.Message}";
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostImportarAsync(IFormFile archivo)
        {
            if (archivo == null || archivo.Length == 0)
            {
                TempData["ErrorMessage"] = "Selecciona un archivo válido para importar.";
                return RedirectToPage();
            }

            if (Path.GetExtension(archivo.FileName).ToLower() != ".csv")
            {
                TempData["ErrorMessage"] = "Por ahora solo se aceptan archivos .csv (en Excel: Guardar como → CSV).";
                return RedirectToPage();
            }

            var importados = 0;
            var saltados = 0;

            try
            {
                using var reader = new StreamReader(archivo.OpenReadStream());
                var primeraLinea = true;

                string? linea;
                while ((linea = await reader.ReadLineAsync()) != null)
                {
                    if (primeraLinea) { primeraLinea = false; continue; }
                    if (string.IsNullOrWhiteSpace(linea)) continue;

                    var col = linea.Split(',', ';');
                    if (col.Length < 3) { saltados++; continue; }

                    var codigo = col[0].Trim();
                    var referencia = col[1].Trim();
                    var descripcion = col[2].Trim();

                    if (string.IsNullOrWhiteSpace(codigo) || string.IsNullOrWhiteSpace(referencia))
                    {
                        saltados++;
                        continue;
                    }

                    var existe = await _context.Productos.AnyAsync(p => p.Codigo_Fix == codigo);
                    if (existe) { saltados++; continue; }

                    _context.Productos.Add(new Producto
                    {
                        Codigo_Fix = codigo,
                        Referencia = referencia,
                        Descripcion = descripcion
                    });
                    importados++;
                }

                await _context.SaveChangesAsync();
                TempData["OkMessage"] = $"Importación completada: {importados} nuevas, {saltados} saltadas (duplicadas o incompletas).";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error al importar: {ex.Message}";
            }

            return RedirectToPage();
        }
    }
}