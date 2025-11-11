using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class PlaylistController : ControllerBase
{
    private readonly PlaylistRepository _repo;
    public PlaylistController(PlaylistRepository repo) => _repo = repo;

    [HttpGet]
    public IActionResult GetAll() => Ok(_repo.GetAllPlaylists());

    [HttpGet("{id}")]
    public IActionResult Get(int id)
    {
        var p = _repo.GetPlaylistByID(id);
        if (p == null) return NotFound();
        return Ok(p);
    }

    [HttpPost]
    public IActionResult Create([FromBody] Playlist playlist)
    {
        _repo.AddPlaylist(playlist);
        return CreatedAtAction(nameof(Get), new { id = playlist.ID }, playlist);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] Playlist playlist)
    {
        if (id != playlist.ID) return BadRequest();
        _repo.UpdatePlaylist(playlist);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        _repo.DeletePlaylist(id);
        return NoContent();
    }
}
