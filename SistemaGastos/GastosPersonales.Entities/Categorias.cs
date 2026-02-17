using System;

namespace GastosPersonales.Entities
{
    
    public class Categoria
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal PresupuestoMensual { get; set; }

        public override string ToString()
        {
            return $"ID: {Id} | {Nombre} | Presupuesto: {PresupuestoMensual:C}";
        }
    }

}