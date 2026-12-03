using System;
using System.ComponentModel.DataAnnotations;

namespace FractureCorp.Data
{
    public class TarjetasImplanteAdjuntos
    {
        [Key]
        public int ID_TarjetasImplanteAdjuntos { get; set; }

        public int ID_TarjetaImplante { get; set; }

        [StringLength(20)]
        public string Tipo { get; set; } = "imagen";

        [StringLength(300)]
        public string Ruta { get; set; } = string.Empty;

        [StringLength(250)]
        public string NombreOriginal { get; set; } = string.Empty;

        public long TamanoBytes { get; set; }

        public DateTime FechaSubida { get; set; } = DateTime.Now;

        public virtual TarjetaImplante Tarjeta { get; set; } = null!;
    }
}