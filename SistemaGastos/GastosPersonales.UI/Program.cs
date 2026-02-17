using System;
using GastosPersonales.BLL;
using GastosPersonales.Entities;

namespace RegistroGastosPersonales.UI
{
    class Program
    {
        // Instanciamos directamente (sin pasar argumentos)
        static CategoriaServicio _categoriaServicio = new CategoriaServicio();
        static GastoServicio _gastoServicio = new GastoServicio();

        static void Main(string[] args)
        {
            // YA NO HAY CONFIGURACIÓN DE DEPENDENCIAS AQUÍ.
            // EL PROGRAMA ES MÁS LIMPIO.

            bool salir = false;
            while (!salir)
            {
                Console.Clear();
                Console.WriteLine("=== SISTEMA DE GASTOS PERSONALES (N-CAPAS ESTRICTO) ===");
                Console.WriteLine("1. Gestión de Gastos");
                Console.WriteLine("2. Gestión de Categorías");
                Console.WriteLine("3. Reportes y Exportación");
                Console.WriteLine("4. Salir");
                Console.Write("Seleccione opción: ");

                switch (Console.ReadLine())
                {
                    case "1": MenuGastos(); break;
                    case "2": MenuCategorias(); break;
                    case "3": MenuReportes(); break;
                    case "4": salir = true; break;
                }
            }
        }

        static void MenuGastos()
        {
            Console.Clear();
            Console.WriteLine("-- GASTOS --");
            Console.WriteLine("1. Registrar Gasto");
            Console.WriteLine("2. Listar Todos");
            Console.WriteLine("3. Buscar (Filtros)");
            Console.Write("Opción: ");

            try
            {
                string op = Console.ReadLine();
                if (op == "1")
                {
                    Console.WriteLine("\nCategorías disponibles:");
                    foreach (var c in _categoriaServicio.Listar()) Console.WriteLine($"ID: {c.Id} - {c.Nombre}");

                    Console.Write("\nID Categoría: ");
                    int idCat = int.Parse(Console.ReadLine());
                    Console.Write("Monto: ");
                    decimal monto = decimal.Parse(Console.ReadLine());
                    Console.Write("Descripción: ");
                    string desc = Console.ReadLine();

                    string resultado = _gastoServicio.Registrar(new Gasto 
                    { 
                        CategoriaId = idCat, 
                        Monto = monto, 
                        Descripcion = desc, 
                        Fecha = DateTime.Now 
                    });
                    
                    Console.WriteLine($"\n>> {resultado}");
                }
                else if (op == "2")
                {
                    foreach (var g in _gastoServicio.Buscar(null, null, null)) 
                        Console.WriteLine(g);
                }
                else if (op == "3")
                {
                    Console.Write("ID Categoría (Enter para omitir): ");
                    string sCat = Console.ReadLine();
                    int? fCat = string.IsNullOrEmpty(sCat) ? (int?)null : int.Parse(sCat);
                    
                    var res = _gastoServicio.Buscar(fCat, null, null);
                    Console.WriteLine($"\nResultados: {res.Count}");
                    foreach(var g in res) Console.WriteLine(g);
                }
            }
            catch (Exception ex) { Console.WriteLine($"ERROR: {ex.Message}"); }
            
            Console.WriteLine("Presione tecla para continuar...");
            Console.ReadKey();
        }

        static void MenuCategorias()
        {
            Console.Clear();
            Console.WriteLine("-- CATEGORÍAS --");
            Console.WriteLine("1. Nueva");
            Console.WriteLine("2. Listar");
            Console.WriteLine("3. Modificar");
            Console.WriteLine("4. Eliminar");
            Console.Write("Opción: ");

            try
            {
                switch(Console.ReadLine())
                {
                    case "1":
                        Console.Write("Nombre: "); string nom = Console.ReadLine();
                        Console.Write("Presupuesto: "); decimal pre = decimal.Parse(Console.ReadLine());
                        _categoriaServicio.Registrar(new Categoria { Nombre = nom, PresupuestoMensual = pre });
                        Console.WriteLine(">> Creada.");
                        break;
                    case "2":
                        foreach(var c in _categoriaServicio.Listar()) Console.WriteLine(c);
                        break;
                    case "3":
                        Console.Write("ID a modificar: "); int idMod = int.Parse(Console.ReadLine());
                        Console.Write("Nuevo Nombre: "); string nNom = Console.ReadLine();
                        Console.Write("Nuevo Presupuesto: "); decimal nPre = decimal.Parse(Console.ReadLine());
                        _categoriaServicio.Modificar(new Categoria { Id = idMod, Nombre = nNom, PresupuestoMensual = nPre });
                        Console.WriteLine(">> Modificada.");
                        break;
                    case "4":
                        Console.Write("ID a eliminar: "); int idDel = int.Parse(Console.ReadLine());
                        _categoriaServicio.Eliminar(idDel);
                        Console.WriteLine(">> Eliminada.");
                        break;
                }
            }
            catch (Exception ex) { Console.WriteLine($"ERROR: {ex.Message}"); }

            Console.WriteLine("Presione tecla para continuar...");
            Console.ReadKey();
        }

        static void MenuReportes()
        {
            Console.Clear();
            Console.WriteLine("-- REPORTES --");
            Console.Write("Mes (1-12): "); int mes = int.Parse(Console.ReadLine());
            Console.Write("Año: "); int anio = int.Parse(Console.ReadLine());
            
            try
            {
                var reporte = _gastoServicio.GenerarReporteEnPantalla(mes, anio);
                Console.WriteLine($"\nResumen {reporte.Periodo}");
                Console.WriteLine($"Total General: {reporte.TotalGeneral:C}");
                Console.WriteLine("Detalle por Categoría:");
                foreach(var d in reporte.Detalle)
                {
                    Console.WriteLine($" - {d.Categoria}: {d.Total:C} ({d.Porcentaje:F2}%)");
                }

                Console.WriteLine("\n¿Desea exportar este reporte a JSON? (S/N)");
                if (Console.ReadLine().ToUpper() == "S")
                {
                    string ruta = _gastoServicio.ExportarResumenJSON(mes, anio);
                    Console.WriteLine($">> Archivo generado en: {ruta}");
                }
            }
            catch (Exception ex) { Console.WriteLine($"ERROR: {ex.Message}"); }
            
            Console.ReadKey();
        }
    }
}