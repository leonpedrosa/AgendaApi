using AgendaApi.Data;
using AgendaApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgendaApi.Controllers;

[ApiController]
// [Authorize]
[Route("api/[controller]")]
public class ContactsController : ControllerBase
{
  private readonly AppDbContext _context;

  public ContactsController(AppDbContext context)
  {
    _context = context;
  }

  [HttpGet]
  public async Task<ActionResult<IEnumerable<Contact>>> GetAll(
    [FromQuery] string? name,
    [FromQuery] string? email,
    [FromQuery] string? phone,
    [FromQuery] string? search)

  {
    
    var query = _context.Contacts.AsQueryable();

    // adiciona filtros dinamicamente, conforme parâmetros presentes
    if (!string.IsNullOrWhiteSpace(name))
        query = query.Where(c => EF.Functions.Like(c.Name, $"%{name}%"));

    if (!string.IsNullOrWhiteSpace(email))
        query = query.Where(c => EF.Functions.Like(c.Email, $"%{email}%"));

    if (!string.IsNullOrWhiteSpace(phone))
      query = query.Where(c => EF.Functions.Like(c.Phone, $"%{phone}%"));

    if (!string.IsNullOrWhiteSpace(search))
      {
        var term = $"%{search}%";
        query = query.Where(c =>
            EF.Functions.Like(c.Name, term.ToLower()) ||
            EF.Functions.Like(c.Email, term.ToLower()) ||
            EF.Functions.Like(c.Phone, term.ToLower())
        );
    }

    var contacts = await query
        .OrderBy(c => c.Name)
        .ToListAsync();

    return Ok(contacts);
  }

  [HttpGet("{id:guid}")]
    public async Task<ActionResult<Contact>> GetById(Guid id)
    {
        var contact = await _context.Contacts.FindAsync(id);

        if (contact == null)
            return NotFound(new { message = "Contato não encontrado." });

        return Ok(contact);
    }
    
    [HttpPost]
    public async Task<ActionResult<Contact>> Create([FromBody] Contact contact)
    {
        _context.Contacts.Add(contact);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = contact.Id }, contact);
    }
    
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, Contact updated)
    {
        var contact = await _context.Contacts.FindAsync(id);

        if (contact == null)
            return NotFound(new { message = "Contato não encontrado." });

        contact.Name = updated.Name;
        contact.Email = updated.Email;
        contact.Phone = updated.Phone;

        await _context.SaveChangesAsync();

        return Ok(contact);
    }
    
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var contact = await _context.Contacts.FindAsync(id);

        if (contact == null)
            return NotFound(new { message = "Contato não encontrado." });

        _context.Contacts.Remove(contact);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}