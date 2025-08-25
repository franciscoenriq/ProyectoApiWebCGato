namespace BibliotecaAPI.DTOs
{
    public record PaginacionDTO(int Pagina = 1, int RecordsPorPagina = 10)
    {
        private const int CantidadMaximaRecordsPorPagina = 50;
        public int Pagina { get; init; } = Math.Max(1, Pagina); //math max devuelve el valor mas grande entre 1 y pagina
        public int RecordsPorPagina { get; init; } =
            Math.Clamp(RecordsPorPagina, 1, CantidadMaximaRecordsPorPagina); // para que la varibla sea entre 1 y cantidadmaximarecorsporpoagina

    }
}
