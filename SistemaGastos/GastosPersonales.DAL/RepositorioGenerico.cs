using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace GastosPersonales.DAL
{
    public class JsonRepository<T> : IRepository<T> where T : class
    {
        private readonly string _rutaArchivo;

        public JsonRepository(string nombreArchivo)
        {
            // Guarda los archivos en la carpeta de ejecución
            string carpetaBase = AppDomain.CurrentDomain.BaseDirectory;
            _rutaArchivo = Path.Combine(carpetaBase, nombreArchivo);
        }

        public List<T> ObtenerTodos()
        {
            // REQUISITO: Validar existencia de archivos y manejar excepciones
            if (!File.Exists(_rutaArchivo)) return new List<T>();

            try
            {
                string json = File.ReadAllText(_rutaArchivo);
                // Si el archivo está vacío, retorna lista nueva
                if (string.IsNullOrWhiteSpace(json)) return new List<T>();
                return JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
            }
            catch (Exception)
            {
                return new List<T>();
            }
        }

        public void Guardar(List<T> lista)
        {
            // REQUISITO: Persistencia consistente
            var opciones = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(lista, opciones);
            File.WriteAllText(_rutaArchivo, json);
        }
    }
}