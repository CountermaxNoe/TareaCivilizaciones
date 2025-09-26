namespace TareaCivilizaciones.Models.ViewModels
{
    public class CivilizacionesControl
    {
        public string Nombre { get; set; } = null!;
        public string? Descripcion { get; set; }
    }
    public class IndexViewModel
    {
        public IEnumerable<CivilizacionesControl> Civilizaciones { get; set; } = null!;
    }
}
