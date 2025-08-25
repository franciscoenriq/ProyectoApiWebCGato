namespace BibliotecaAPI
{
    public interface IRepositorioValores
    {
        IEnumerable<Entidades.Valor> ObtenerValores();
        void InsertarValor(Entidades.Valor valor);

    }
}
