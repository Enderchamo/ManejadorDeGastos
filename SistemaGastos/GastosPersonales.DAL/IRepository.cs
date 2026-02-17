using System.Collections.Generic;

namespace GastosPersonales.DAL
{

    public interface IRepository<T>
    {
        List<T> ObtenerTodos();
        void Guardar(List<T> lista);
    }
}