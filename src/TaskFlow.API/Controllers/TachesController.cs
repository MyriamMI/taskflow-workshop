using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskFlow.API.DTOs;
using TaskFlow.Data;
using TaskFlow.Data.Entities;

namespace TaskFlow.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TachesController : ControllerBase

{
    private readonly TaskFlowDbContext _db;
    public TachesController(TaskFlowDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<List<TacheDto>>> GetAll() =>
        await _db.Taches.Select(t => new TacheDto
        {
            Id = t.Id,
            Titre = t.Titre,
            Description = t.Description,
            Priorite = t.Priorite,
            Statut = t.Statut,
            DateEcheance = t.DateEcheance
        }).ToListAsync();

    [HttpGet("{id}")]
    public async Task<ActionResult<TacheDto>> GetById(int id)
    {
        var tache = await _db.Taches.FindAsync(id);
        if (tache is null) return NotFound();
        return new TacheDto { Id = tache.Id, Titre = tache.Titre, Priorite = tache.Priorite, Statut = tache.Statut };
    }

    [HttpPost]
    public async Task<ActionResult<TacheDto>> Create(CreerTacheDto dto)
    {
        var tache = new Tache { Titre = dto.Titre, Description = dto.Description, Priorite = dto.Priorite, DateEcheance = dto.DateEcheance };
        _db.Taches.Add(tache);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = tache.Id }, new TacheDto { Id = tache.Id, Titre = tache.Titre });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, TacheDto dto)
    {
        var tache = await _db.Taches.FindAsync(id);
        if (tache is null) return NotFound();
        tache.Titre = dto.Titre; tache.Description = dto.Description;
        tache.Priorite = dto.Priorite; tache.Statut = dto.Statut;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var tache = await _db.Taches.FindAsync(id);
        if (tache is null) return NotFound();
        _db.Taches.Remove(tache);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}