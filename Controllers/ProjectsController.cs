using DevExpress.DataProcessing.InMemoryDataProcessor;
using Microsoft.AspNetCore.Mvc;
using MyPortfolio.Models;
using System.Text.Json;

namespace MyPortfolio.Controllers
{
    public class ProjectsController : Controller
    {
        public IActionResult Proj()
        {
            var jsonFilePath = Path.Combine(Directory.GetCurrentDirectory(), "Data", "Projects.json");

            
            var jsonData = System.IO.File.ReadAllText(jsonFilePath);

            var proj = JsonSerializer.Deserialize<List<Pj>>(jsonData);

            return View(proj); 
        }
        public IActionResult Journey()
        {
            var jsonPath = Path.Combine(Directory.GetCurrentDirectory(), "Data", "experience.json");
            var json = System.IO.File.ReadAllText(jsonPath);
            var experiences = JsonSerializer.Deserialize<List<Experience>>(json);
            return View(experiences);
        }
    }
}
