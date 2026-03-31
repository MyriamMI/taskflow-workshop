using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Data;
using TaskFlow.Domain.Models;

namespace TaskFlow.API.Controllers
{
    /// <summary>
    /// Controleur API REST pour la gestion des categories
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly TaskFlowDbContext _context;

        public CategoriesController(TaskFlowDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// GET /api/categories - Liste toutes les categories
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<Categorie>>> GetCategories()
        {
            return await _context.Categories.ToListAsync();
        }

        /// <summary>
        /// GET /api/categories/{id} - Obtenir une categorie par ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<Categorie>> GetCategorie(int id)
        {
            var categorie = await _context.Categories.FindAsync(id);
            if (categorie == null)
                return NotFound();

            return categorie;
        }

        /// <summary>
        /// POST /api/categories - Creer une nouvelle categorie
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<Categorie>> CreateCategorie([FromBody] Categorie categorie)
        {
            _context.Categories.Add(categorie);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCategorie), new { id = categorie.Id }, categorie);
        }
    }
}
