namespace BibliotecaAPI
{
    public class ServicioTransient
    {
        private readonly Guid guid;
        public ServicioTransient()
        {
            guid = Guid.NewGuid();
        }
        public Guid ObtenerGuid => guid;

    }
    public class ServicioScoped
    {
        private readonly Guid guid;
        public ServicioScoped()
        {
            guid = Guid.NewGuid();
        }
        public Guid ObtenerGuid => guid;

    }
    public class ServicioSingleton
    {
        private readonly Guid guid;
        public ServicioSingleton()
        {
            guid = Guid.NewGuid();
        }
        public Guid ObtenerGuid => guid;

    }
}
