using Microsoft.AspNetCore.Mvc;
using Vessels_crud.Data;
using Vessels_crud.Models.Entities;

namespace Vessels_crud.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VesselsController : ControllerBase
{
    private readonly IVesselRepository _repository;

    public VesselsController(IVesselRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var items = await _repository.GetAllAsync();
        return Ok(items);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Vessel vessel)
    {
        vessel.Id = Guid.NewGuid();
        var rows = await _repository.CreateAsync(vessel);
        if (rows <= 0) return BadRequest();
        return CreatedAtAction(nameof(GetById), new { id = vessel.Id }, vessel);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] Vessel vessel)
    {
        if (id != vessel.Id) return BadRequest();
        var existing = await _repository.GetByIdAsync(id);
        if (existing is null) return NotFound();
        var rows = await _repository.UpdateAsync(vessel);
        if (rows <= 0) return BadRequest();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing is null) return NotFound();
        var rows = await _repository.DeleteAsync(id);
        if (rows <= 0) return BadRequest();
        return NoContent();
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var item = await _repository.GetByIdAsync(id);
        if (item is null) return NotFound();
        return Ok(item);
    }
}
