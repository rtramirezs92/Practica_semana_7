using Practica_semana_7.Models;

namespace Practica_semana_7.Data
{
    public class VecinosRepo
    {
        private static readonly List<Vecino> _libros = new();

        private static int _nextId = 1;

        public static IEnumerable<Vecino> ObtenerTodos() => _libros.AsReadOnly();


        public static void Agregar(Vecino v)
        {
            v.Id = _nextId++;
            _libros.Add(v);
        }

    }
}
