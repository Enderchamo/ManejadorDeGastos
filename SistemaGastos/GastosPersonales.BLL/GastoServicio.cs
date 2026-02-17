using System;
using System.Collections.Generic; // Faltaba esto
using System.Linq; // Faltaba esto
using System.IO;
using System.Text.Json;
using GastosPersonales.Entities;
using GastosPersonales.DAL;

namespace GastosPersonales.BLL
{
    public class GastoServicio
    {
        private readonly IRepository<Gasto> _repoGasto;
        private readonly IRepository<Categoria> _repoCategoria;

        // CONSTRUCTOR SIN PARÁMETROS
        public GastoServicio()
        {
            _repoGasto = new JsonRepository<Gasto>("gastos.json");
            _repoCategoria = new JsonRepository<Categoria>("categorias.json");
        }

        public string Registrar(Gasto gasto)
        {
            if (gasto.Monto <= 0) throw new Exception("El monto debe ser positivo.");

            var categorias = _repoCategoria.ObtenerTodos();
            var cat = categorias.FirstOrDefault(c => c.Id == gasto.CategoriaId);
            
            if (cat == null) throw new Exception("Categoría no encontrada.");

            var gastosMes = _repoGasto.ObtenerTodos()
                .Where(g => g.CategoriaId == gasto.CategoriaId && 
                            g.Fecha.Month == gasto.Fecha.Month && 
                            g.Fecha.Year == gasto.Fecha.Year)
                .Sum(g => g.Monto);

            string mensaje = "Gasto registrado correctamente.";
            if ((gastosMes + gasto.Monto) > cat.PresupuestoMensual)
            {
                mensaje = $"[ALERTA PRESUPUESTO] Gasto registrado, pero ha excedido el presupuesto de '{cat.Nombre}'.";
            }

            var lista = _repoGasto.ObtenerTodos();
            gasto.Id = lista.Any() ? lista.Max(g => g.Id) + 1 : 1;
            
            lista.Add(gasto);
            _repoGasto.Guardar(lista);

            return mensaje;
        }

        public List<Gasto> Buscar(int? catId, DateTime? inicio, DateTime? fin)
        {
            var query = _repoGasto.ObtenerTodos().AsEnumerable();

            if (catId.HasValue) query = query.Where(g => g.CategoriaId == catId.Value);
            if (inicio.HasValue) query = query.Where(g => g.Fecha.Date >= inicio.Value.Date);
            if (fin.HasValue) query = query.Where(g => g.Fecha.Date <= fin.Value.Date);

            return query.ToList();
        }

        public ReporteMensual GenerarReporteEnPantalla(int mes, int anio)
        {
            var gastos = _repoGasto.ObtenerTodos()
                .Where(g => g.Fecha.Month == mes && g.Fecha.Year == anio)
                .ToList();
            
            var categorias = _repoCategoria.ObtenerTodos();
            decimal totalGeneral = gastos.Sum(g => g.Monto);

            var reporte = new ReporteMensual
            {
                Periodo = $"{mes}/{anio}",
                TotalGeneral = totalGeneral,
                Detalle = new List<DetalleCategoria>()
            };

            if (totalGeneral == 0) return reporte;

            var grupos = gastos.GroupBy(g => g.CategoriaId);
            foreach(var grupo in grupos)
            {
                decimal totalCat = grupo.Sum(g => g.Monto);
                reporte.Detalle.Add(new DetalleCategoria
                {
                    Categoria = categorias.FirstOrDefault(c => c.Id == grupo.Key)?.Nombre ?? "Desconocido",
                    Total = totalCat,
                    Porcentaje = (double)((totalCat / totalGeneral) * 100)
                });
            }
            return reporte;
        }

        public string ExportarResumenJSON(int mes, int anio)
        {
            var reporte = GenerarReporteEnPantalla(mes, anio);
            
            if (reporte.TotalGeneral == 0 && reporte.Detalle.Count == 0) 
                throw new Exception("No hay datos para exportar en este mes.");

            string nombreArchivo = $"resumen_{anio}_{mes:D2}.json";
            string ruta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, nombreArchivo);

            var opciones = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(reporte, opciones);
            
            File.WriteAllText(ruta, json);
            return ruta;
        }
    }
}