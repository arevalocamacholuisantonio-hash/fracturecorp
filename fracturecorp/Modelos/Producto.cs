using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FractureCorp.Data
{
    public class Producto
    {
        [Key]
        [StringLength(50)]
        public string Codigo_Fix { get; set; } = string.Empty; 

        [Required]
        [StringLength(50)]
        public string Referencia { get; set; } = string.Empty;

        [Required]
        [StringLength(250)]
        public string Descripcion { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Nombre_Generico { get; set; }

        [StringLength(100)]
        public string? Registro_Invima { get; set; }

        public DateTime? Fecha_Vencimiento_Invima { get; set; }

        [StringLength(150)]
        public string? Fabricante { get; set; }

        [StringLength(50)]
        public string? Pais_Origen { get; set; }

        [StringLength(10)]
        public string? Clasificacion_Riesgo { get; set; }

        [StringLength(50)]
        public string? Tipo_Producto { get; set; }
        
        [StringLength(100)]
        public string ? NombreRegSanitario { get; set; }

        [StringLength(100)]
        public string? Provedor { get; set; }

        [StringLength(100)]
        public string? LineaNegocio { get; set; }
        
        public decimal? Iva { get; set; }

        public decimal? TipoIva { get; set; }

        [StringLength(100)]
        public string? Pos { get; set; }

        [StringLength(100)]
        public string? UnidadMedida { get; set; }

        [StringLength(100)]
        public string? UnidadVenta { get; set; }

        public int? CantEmpaque { get; set; }

        public decimal? Peso { get; set; }
        
        [StringLength(100)]
        public string? Presentacion { get; set; }

        [StringLength(100)]
        public string? Marca { get; set; }

        [StringLength(100)]
        public string? Especialidad { get; set; }

        [StringLength(100)]
        public string? Material { get; set; }

        [StringLength(100)]
        public string? Calibre { get; set; }

        [StringLength(100)]
        public string? DireccionProveedor { get; set; }

        public int? ID_Linea { get; set; }

        [ForeignKey("ID_Linea")]
        public virtual Linea? Linea { get; set; }



    }
}