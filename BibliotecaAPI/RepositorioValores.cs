using BibliotecaAPI.Entidades;

namespace BibliotecaAPI
{
    public class RepositorioValores: IRepositorioValores
    {
        private List<Valor> _valores;
        public RepositorioValores()
        {
            _valores = new List<Valor>()
            {
                new Valor {Id = 1, Nombre = "Valor 1"},
                new Valor {Id = 1, Nombre = "Valor 1"}
            };
        }
         public IEnumerable<Valor> ObtenerValores()
        {
            return _valores;

        }
        public void InsertarValor(Valor valor)
        {
            _valores.Add(valor);
        }

    }
}
