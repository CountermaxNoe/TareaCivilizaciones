namespace TareaCivilizaciones.Models.ViewModels
{
    public class DiosViewModel
    {
        public string Nombre { get; set; } = null!;
        public string? Genero { get; set; }
        public string? Dominio { get; set; }
        public string? Descripcion { get; set; }
    }

    public class CivilizacionViewModel
    {
        public string Nombre { get; set; } = null!;
        public IEnumerable<DiosViewModel> Dioses { get; set; } = null!;

    }

}
