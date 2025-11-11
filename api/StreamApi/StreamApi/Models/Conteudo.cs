public class Conteudo
{
    public int ID { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public int CriadorID { get; set; }
    public Criador Criador { get; set; } = null!; // null-forgiving se preferir
}
