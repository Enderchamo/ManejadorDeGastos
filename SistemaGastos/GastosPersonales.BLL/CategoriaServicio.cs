using System;
using System.Collections.Generic;
using System.Linq;
using GastosPersonales.Entities;
using GastosPersonales.DAL;

namespace GastosPersonales.BLL
{
    public class CategoriaServicio
    {
        private readonly IRepository<Categoria> _repoCategoria;
        private readonly IRepository<Gasto> _repoGasto;

        // CONSTRUCTOR SIN PARÁMETROS
        // La propia BLL decide qué repositorio usar y cómo se llaman los archivos.
        public CategoriaServicio()
        {
            _repoCategoria = new JsonRepository<Categoria>("categorias.json");
            _repoGasto = new JsonRepository<Gasto>("gastos.json");
        }

        public List<Categoria> Listar() => _repoCategoria.ObtenerTodos();

        public void Registrar(Categoria categoria)
        {
            var lista = _repoCategoria.ObtenerTodos();

            if (lista.Any(c => c.Nombre.Equals(categoria.Nombre, StringComparison.OrdinalIgnoreCase)))
                throw new Exception("Error: Ya existe una categoría con ese nombre.");

            categoria.Id = lista.Any() ? lista.Max(c => c.Id) + 1 : 1;
            lista.Add(categoria);
            _repoCategoria.Guardar(lista);
        }

        public void Modificar(Categoria catModificada)
        {
            var lista = _repoCategoria.ObtenerTodos();
            var actual = lista.FirstOrDefault(c => c.Id == catModificada.Id);
            if (actual == null) throw new Exception("Categoría no encontrada.");

            if (lista.Any(c => c.Nombre.Equals(catModificada.Nombre, StringComparison.OrdinalIgnoreCase) && c.Id != catModificada.Id))
                throw new Exception("El nombre ya está en uso.");

            actual.Nombre = catModificada.Nombre;
            actual.PresupuestoMensual = catModificada.PresupuestoMensual;
            _repoCategoria.Guardar(lista);
        }

        public void Eliminar(int id)
        {
            var gastos = _repoGasto.ObtenerTodos();
            if (gastos.Any(g => g.CategoriaId == id))
                throw new Exception("No se puede eliminar: La categoría tiene gastos asociados.");

            var lista = _repoCategoria.ObtenerTodos();
            var item = lista.FirstOrDefault(c => c.Id == id);
            if (item != null)
            {
                lista.Remove(item);
                _repoCategoria.Guardar(lista);
            }
        }
    }
}