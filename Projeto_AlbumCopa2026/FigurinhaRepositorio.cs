using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Projeto_AlbumCopa2026
{
    public static class FigurinhaRepositorio
    {
        private static string PastaFigurinhas
        {
            get
            {
                return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Figurinhas");
            }
        }

        public static List<Figurinha> Listar()
        {
            List<Figurinha> figurinhas = new List<Figurinha>();

            if (!Directory.Exists(PastaFigurinhas))
                return figurinhas;

            string[] arquivos = Directory.GetFiles(PastaFigurinhas, "*.txt");

            foreach (string arquivo in arquivos)
            {
                Figurinha figurinha = CarregarDoArquivo(arquivo);

                if (figurinha != null)
                    figurinhas.Add(figurinha);
            }

            figurinhas.Sort(delegate (Figurinha a, Figurinha b)
            {
                return string.Compare(a.Nome, b.Nome, StringComparison.CurrentCultureIgnoreCase);
            });

            return figurinhas;
        }

        public static Figurinha BuscarPorId(string id)
        {
            string arquivo = GetCaminhoArquivo(id);

            if (!File.Exists(arquivo))
                return null;

            return CarregarDoArquivo(arquivo);
        }

        public static void Salvar(Figurinha figurinha)
        {
            if (!Directory.Exists(PastaFigurinhas))
                Directory.CreateDirectory(PastaFigurinhas);

            File.WriteAllText(GetCaminhoArquivo(figurinha.Id), MontarConteudo(figurinha), Encoding.UTF8);
        }

        public static void Excluir(string id)
        {
            string arquivo = GetCaminhoArquivo(id);

            if (File.Exists(arquivo))
                File.Delete(arquivo);
        }

        private static string GetCaminhoArquivo(string id)
        {
            return Path.Combine(PastaFigurinhas, id + ".txt");
        }

        private static string MontarConteudo(Figurinha figurinha)
        {
            return
                "ID=" + Encode(figurinha.Id) + Environment.NewLine +
                "FOTO=" + Encode(figurinha.Foto) + Environment.NewLine +
                "NOME=" + Encode(figurinha.Nome) + Environment.NewLine +
                "SELECAO=" + Encode(figurinha.Selecao) + Environment.NewLine +
                "TIPO=" + Encode(figurinha.Tipo) + Environment.NewLine +
                "OBTIDO=" + figurinha.Obtido + Environment.NewLine +
                "DESEJADO=" + figurinha.Desejado;
        }

        private static Figurinha CarregarDoArquivo(string arquivo)
        {
            try
            {
                Dictionary<string, string> campos = new Dictionary<string, string>();
                string[] linhas = File.ReadAllLines(arquivo, Encoding.UTF8);

                foreach (string linha in linhas)
                {
                    int posicaoIgual = linha.IndexOf('=');

                    if (posicaoIgual <= 0)
                        continue;

                    string chave = linha.Substring(0, posicaoIgual);
                    string valor = linha.Substring(posicaoIgual + 1);
                    campos[chave] = valor;
                }

                Figurinha figurinha = new Figurinha();
                figurinha.Id = Decode(GetCampo(campos, "ID"));
                figurinha.Foto = Decode(GetCampo(campos, "FOTO"));
                figurinha.Nome = Decode(GetCampo(campos, "NOME"));
                figurinha.Selecao = Decode(GetCampo(campos, "SELECAO"));
                figurinha.Tipo = Decode(GetCampo(campos, "TIPO"));
                figurinha.Obtido = GetBooleano(campos, "OBTIDO");
                figurinha.Desejado = GetBooleano(campos, "DESEJADO");

                if (string.IsNullOrWhiteSpace(figurinha.Id))
                    figurinha.Id = Path.GetFileNameWithoutExtension(arquivo);

                return figurinha;
            }
            catch
            {
                return null;
            }
        }

        private static string GetCampo(Dictionary<string, string> campos, string chave)
        {
            return campos.ContainsKey(chave) ? campos[chave] : "";
        }

        private static bool GetBooleano(Dictionary<string, string> campos, string chave)
        {
            bool valor;
            return bool.TryParse(GetCampo(campos, chave), out valor) && valor;
        }

        private static string Encode(string valor)
        {
            if (valor == null)
                valor = "";

            return Convert.ToBase64String(Encoding.UTF8.GetBytes(valor));
        }

        private static string Decode(string valor)
        {
            if (string.IsNullOrEmpty(valor))
                return "";

            try
            {
                return Encoding.UTF8.GetString(Convert.FromBase64String(valor));
            }
            catch
            {
                return valor;
            }
        }
    }
}
