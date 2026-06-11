using System;

namespace Projeto_AlbumCopa2026
{
    public class Figurinha
    {
        public string Id { get; set; }
        public string Foto { get; set; }
        public string Nome { get; set; }
        public string Selecao { get; set; }
        public string Tipo { get; set; }
        public bool Obtido { get; set; }
        public bool Desejado { get; set; }

        public Figurinha()
        {
            Id = Guid.NewGuid().ToString("N");
            Foto = "";
            Nome = "";
            Selecao = "";
            Tipo = "";
        }
    }
}
