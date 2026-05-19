using Microsoft.AspNetCore.Mvc;
using Pluralsight_ASPdotNET_2_SampleEmpty.Models;
using Pluralsight_ASPdotNET_2_SampleEmpty.Models.ViewModels;

namespace Pluralsight_ASPdotNET_2_SampleEmpty.Controllers
{
    public class PieController : Controller
    {
        private readonly IPieRepository _pieRepository;
        private readonly ICategoryRepository _categoryRepository;

        public PieController(IPieRepository pieRepository, ICategoryRepository categoryRepository)
        {
            _pieRepository = pieRepository;
            _categoryRepository = categoryRepository;
        } 

        public IActionResult List()
        {
            //ViewBag.CurrentCategory = "Cheese Cakes";
            //return View(_pieRepository.AllPies);
            PieListViewModel piesListViewModel = new PieListViewModel
                (_pieRepository.AllPies, "Cheese Cakes");
            return View(piesListViewModel);
        }
    }
}