using System;

namespace GastosPersonales.Entities
{
public class ReporteMensual
    {
        public string Periodo { get; set; }
        public decimal TotalGeneral { get; set; }
        public System.Collections.Generic.List<DetalleCategoria> Detalle { get; set; }
    }

} 