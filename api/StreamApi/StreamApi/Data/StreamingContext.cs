using Microsoft.EntityFrameworkCore;

public class StreamingContext : DbContext
{
    public StreamingContext(DbContextOptions<StreamingContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Criador> Criadores { get; set; }
    public DbSet<Conteudo> Conteudos { get; set; }
    public DbSet<Playlist> Playlists { get; set; }
    public DbSet<ItemPlaylist> ItemPlaylists { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // chave composta para ItemPlaylist
        modelBuilder.Entity<ItemPlaylist>()
            .HasKey(ip => new { ip.PlaylistID, ip.ConteudoID });

        // Playlist -> ItemPlaylist (1 para muitos)
        modelBuilder.Entity<Playlist>()
            .HasMany(p => p.Items)
            .WithOne(i => i.Playlist)
            .HasForeignKey(i => i.PlaylistID);

        // Criador -> Conteudos (1 para muitos)
        modelBuilder.Entity<Criador>()
            .HasMany(c => c.Conteudos)
            .WithOne(cnt => cnt.Criador)
            .HasForeignKey(cnt => cnt.CriadorID);

        // Usuario -> Playlist (1 para muitos)
        modelBuilder.Entity<Usuario>()
            .HasMany(u => u.Playlists)
            .WithOne(p => p.Usuario)
            .HasForeignKey(p => p.UsuarioID);

        base.OnModelCreating(modelBuilder);
    }
}
