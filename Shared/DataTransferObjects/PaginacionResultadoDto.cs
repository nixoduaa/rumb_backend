namespace Shared.DataTransferObjects
{
    public class PaginacionResultadoDto<T>
    {
        public IEnumerable<T> Items { get; set; } = new List<T>();
        public int TotalRegistros { get; set; }
        public int PaginaActual { get; set; }
        public int TamanoPagina { get; set; }
    }
}
