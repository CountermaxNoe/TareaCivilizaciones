using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TareaCivilizaciones.Models.Entities;
using TareaCivilizaciones.Models.ViewModels;

namespace TareaCivilizaciones.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            MitologiaMexicanaContext ctx = new();
            IndexViewModel vm = new IndexViewModel();

            vm.Civilizaciones = ctx.Civilizaciones.OrderBy(x => EF.Functions.Random()).Take(3)
                .Select(x => new CivilizacionesControl
                {
                    Nombre = x.Nombre,
                    Descripcion = x.Descripcion
                }).ToList();

            return View(vm);
        }

        public IActionResult Civilizaciones()
        {
            MitologiaMexicanaContext ctx = new();
            TodasCivilizaciones vm = new();

            vm.TotalCivilizaciones = ctx.Civilizaciones.Select(x => new CivilizacionesViewModel
            {
                Nombre = x.Nombre,
                PeriodoFin = x.PeriodoFin,
                PeriodoInicio = x.PeriodoInicio,
                Region = x.Region,
                Capital = x.Capital,
                Lengua = x.Lengua,
                Descripcion = x.Descripcion
            }).ToList();

            return View(vm);
        }
        public IActionResult Dioses(int id)
        {
            MitologiaMexicanaContext ctx = new();

            var civilizaciones = ctx.Civilizaciones.Select(x => new CivilizacionViewModel
            {
                Nombre = x.Nombre,
                Dioses = ctx.Dioses.Select(y=> new DiosViewModel
                {
                    Nombre= y.NombreGeneral,
                    Descripcion= y.Descripcion,
                    Dominio= y.Dominio,
                    Genero= y.Genero
                }).ToList()
            }).ToList();

            return View(civilizaciones);
        }

    }
}
