using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

public class PlaylistRepository
{
    private readonly StreamingContext _context;
    public PlaylistRepository(StreamingContext context) => _context = context;

    public List<Playlist> GetAllPlaylists() =>
        _context.Playlists.Include(p => p.Items).ThenInclude(i => i.Conteudo).ToList();

    public void AddPlaylist(Playlist playlist)
    {
        // 1) Verifica se existe o usuário com esse ID
        var userExists = _context.Usuarios.Any(u => u.ID == playlist.UsuarioID);
        if (!userExists)
        {
            throw new InvalidOperationException($"Usuário com ID {playlist.UsuarioID} não existe.");
        }

        // 2) Garantir que EF não tente inserir um usuário novo (se playlist.Usuario estiver preenchido)
        if (playlist.Usuario != null)
        {
            // Marca a entidade Usuario como 'Unchanged' para não tentar INSERT
            _context.Entry(playlist.Usuario).State = EntityState.Unchanged;
        }

        _context.Playlists.Add(playlist);
        _context.SaveChanges();
    }


    public Playlist? GetPlaylistByID(int id) =>
    _context.Playlists.Include(p => p.Items).ThenInclude(i => i.Conteudo)
           .FirstOrDefault(p => p.ID == id);


    public void UpdatePlaylist(Playlist playlist)
    {
        _context.Playlists.Update(playlist);
        _context.SaveChanges();
    }

    public void DeletePlaylist(int id)
    {
        var p = _context.Playlists.Find(id);
        if (p != null)
        {
            _context.Playlists.Remove(p);
            _context.SaveChanges();
        }
    }
}
