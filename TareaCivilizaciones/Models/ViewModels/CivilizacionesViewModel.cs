namespace TareaCivilizaciones.Models.ViewModels
{
    public class CivilizacionesViewModel
    {
        public string Nombre { get; set; } = null!;

        public int? PeriodoInicio { get; set; }

        public int? PeriodoFin { get; set; }

        public string? Region { get; set; }

        public string? Capital { get; set; }

        public string? Lengua { get; set; }

        public string? Descripcion { get; set; }
    }

    public class TodasCivilizaciones
    {
        public IEnumerable<CivilizacionesViewModel> TotalCivilizaciones { get; set; }= null!;
    }
}
