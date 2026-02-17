using System;

namespace GastosPersonales.Entities
{

    public class Gasto
    {
        public int Id { get; set; }
        public int CategoriaId { get; set; }
        public decimal Monto { get; set; }
        public DateTime Fecha { get; set; }
        public string Descripcion { get; set; }

        public override string ToString()
        {
            return $"ID: {Id} | Fecha: {Fecha.ToShortDateString()} | Monto: {Monto:C} | Desc: {Descripcion}";
        }
    }
}