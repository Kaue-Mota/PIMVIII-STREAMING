using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class UsuarioController : ControllerBase
{
    private readonly StreamingContext _context;

    public UsuarioController(StreamingContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_context.Usuarios.Include(u => u.Playlists).ToList());
    }

    [HttpGet("{id}")]
    public IActionResult Get(int id)
    {
        var usuario = _context.Usuarios
            .Include(u => u.Playlists)
            .FirstOrDefault(u => u.ID == id);

        if (usuario == null)
            return NotFound();

        return Ok(usuario);
    }

    [HttpPost]
    public IActionResult Create([FromBody] Usuario usuario)
    {
        _context.Usuarios.Add(usuario);
        _context.SaveChanges();
        return CreatedAtAction(nameof(Get), new { id = usuario.ID }, usuario);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] Usuario usuario)
    {
        if (id != usuario.ID)
            return BadRequest();

        _context.Usuarios.Update(usuario);
        _context.SaveChanges();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var usuario = _context.Usuarios.Find(id);
        if (usuario == null)
            return NotFound();

        _context.Usuarios.Remove(usuario);
        _context.SaveChanges();
        return NoContent();
    }
}
