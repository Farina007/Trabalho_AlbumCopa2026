using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Projeto_AlbumCopa2026
{
    public partial class ListagemFigurinhas : Form
    {
        private List<Figurinha> _figurinhas = new List<Figurinha>();

        public ListagemFigurinhas()
        {
            InitializeComponent();
            CarregarFigurinhas();
        }

        private void CarregarFigurinhas()
        {
            _figurinhas = FigurinhaRepositorio.Listar();
            AplicarFiltros();
        }

        private void AplicarFiltros()
        {
            IEnumerable<Figurinha> resultado = _figurinhas;
            string filtro = txtFiltro.Text.Trim();


            if (chkFiltroObtidas.Checked)
                resultado = resultado.Where(f => f.Obtido);

            if (chkFiltroDesejadas.Checked)
                resultado = resultado.Where(f => f.Desejado);

            PreencherLista(resultado.ToList());
        }

        private void PreencherLista(List<Figurinha> figurinhas)
        {
            lstRegistro.Items.Clear();

            foreach (Figurinha figurinha in figurinhas)
                lstRegistro.Items.Add(new ItemFigurinha(figurinha.Id, figurinha.Nome));

            if (lstRegistro.Items.Count > 0)
                lstRegistro.SelectedIndex = 0;
            else
                LimparDetalhes();
        }

        private Image CarregarImagem(string caminho)
        {
            if (string.IsNullOrWhiteSpace(caminho) || !File.Exists(caminho))
                return null;

            try
            {
                using (FileStream stream = new FileStream(caminho, FileMode.Open, FileAccess.Read))
                using (Image imagem = Image.FromStream(stream))
                {
                    return new Bitmap(imagem);
                }
            }
            catch
            {
                return null;
            }
        }

        private Figurinha GetFigurinhaSelecionada()
        {
            ItemFigurinha item = lstRegistro.SelectedItem as ItemFigurinha;

            if (item == null)
                return null;

            return FigurinhaRepositorio.BuscarPorId(item.Id);
        }

        private void MostrarDetalhes(Figurinha figurinha)
        {
            if (figurinha == null)
            {
                LimparDetalhes();
                return;
            }

            pcbImagem.Image = CarregarImagem(figurinha.Foto);
            txtNome.Text = figurinha.Nome;
            txtSelecao.Text = figurinha.Selecao;
            txtRaridade.Text = figurinha.Tipo;
            chkObtida.Checked = figurinha.Obtido;
            chkDesejada.Checked = figurinha.Desejado;
        }

        private void LimparDetalhes()
        {
            pcbImagem.Image = null;
            txtNome.Clear();
            txtSelecao.Clear();
            txtRaridade.Clear();
            chkObtida.Checked = false;
            chkDesejada.Checked = false;
        }

        private void SalvarStatus(Figurinha figurinha)
        {
            if (figurinha == null)
                return;

            FigurinhaRepositorio.Salvar(figurinha);
            CarregarFigurinhas();
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            AplicarFiltros();
        }

        private void filtro_TextChanged(object sender, EventArgs e)
        {
            AplicarFiltros();
        }

        private void filtro_CheckedChanged(object sender, EventArgs e)
        {
            AplicarFiltros();
        }

        private void lstRegistro_SelectedIndexChanged(object sender, EventArgs e)
        {
            MostrarDetalhes(GetFigurinhaSelecionada());
        }

        private void btnVisualizar_Click(object sender, EventArgs e)
        {
            Figurinha figurinha = GetFigurinhaSelecionada();

            if (figurinha == null)
                return;

            CadastroFigurinhas frm = new CadastroFigurinhas(figurinha.Id);
            frm.ShowDialog();
            CarregarFigurinhas();
        }

        private void btnObtida_Click(object sender, EventArgs e)
        {
            Figurinha figurinha = GetFigurinhaSelecionada();

            if (figurinha == null)
                return;

            figurinha.Obtido = !figurinha.Obtido;
            SalvarStatus(figurinha);
        }

        private void btnDesejada_Click(object sender, EventArgs e)
        {
            Figurinha figurinha = GetFigurinhaSelecionada();

            if (figurinha == null)
                return;

            figurinha.Desejado = !figurinha.Desejado;
            SalvarStatus(figurinha);
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            Figurinha figurinha = GetFigurinhaSelecionada();

            if (figurinha == null)
                return;

            DialogResult confirmacao = MessageBox.Show(
                "Deseja realmente excluir esta figurinha?",
                "Confirmação",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmacao == DialogResult.Yes)
            {
                FigurinhaRepositorio.Excluir(figurinha.Id);
                CarregarFigurinhas();
            }
        }

        private class ItemFigurinha
        {
            public string Id { get; private set; }
            private string Nome { get; set; }

            public ItemFigurinha(string id, string nome)
            {
                Id = id;
                Nome = nome;
            }

            public override string ToString()
            {
                return Nome;
            }
        }

    }
}
