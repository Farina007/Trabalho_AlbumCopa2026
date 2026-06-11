using System;
using System.Drawing;
using System.Windows.Forms;

namespace Projeto_AlbumCopa2026
{
    public partial class CadastroFigurinhas : Form
    {
        private string _idFigurinha;

        public CadastroFigurinhas()
        {
            InitializeComponent();
            PrepararTela();
        }

        public CadastroFigurinhas(string idFigurinha)
        {
            InitializeComponent();
            PrepararTela();

            _idFigurinha = idFigurinha;
            CarregarFigurinha();
        }

        private void PrepararTela()
        {
            Text = "Cadastro Figurinhas Copa 2026";
            pictureBox1.BackgroundImage = Properties.Resources.Copa_Do_Mundo_FIFA_2026___Kit_Com_12_Envelopes___Panini_removebg_preview;
            pictureBox1.Image = Properties.Resources.Copa_Do_Mundo_FIFA_2026___Kit_Com_12_Envelopes___Panini_removebg_preview;
            openFileDialog1.Filter = "Imagens|*.jpg;*.jpeg;*.png;*.bmp;*.gif|Todos os arquivos|*.*";
            openFileDialog1.Title = "Selecione a foto da figurinha";
            checkedListBox1.CheckOnClick = true;
            checkedListBox1.ItemCheck += checkedListBox1_ItemCheck;
        }

        private void CarregarFigurinha()
        {
            Figurinha figurinha = FigurinhaRepositorio.BuscarPorId(_idFigurinha);

            if (figurinha == null)
            {
                MessageBox.Show("Figurinha não encontrada.", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }

            txtDiretorio.Text = figurinha.Foto;
            pcbImagem.ImageLocation = figurinha.Foto;
            textBox1.Text = figurinha.Nome;
            comboBox1.Text = figurinha.Selecao;
            MarcarTipo(figurinha.Tipo);
            checkBox1.Checked = figurinha.Obtido;
            checkBox2.Checked = figurinha.Desejado;

            btnSalvar.Text = "Atualizar";
        }

        private void MarcarTipo(string tipo)
        {
            for (int i = 0; i < checkedListBox1.Items.Count; i++)
                checkedListBox1.SetItemChecked(i, checkedListBox1.Items[i].ToString() == tipo);
        }

        private string GetTipoSelecionado()
        {
            if (checkedListBox1.CheckedItems.Count == 0)
                return "";

            return checkedListBox1.CheckedItems[0].ToString();
        }

        private bool ValidarCadastro()
        {
            if (string.IsNullOrWhiteSpace(txtDiretorio.Text))
            {
                MessageBox.Show("Selecione a foto da figurinha.", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Informe o nome da figurinha.", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(comboBox1.Text))
            {
                MessageBox.Show("Informe a seleção.", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBox1.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(GetTipoSelecionado()))
            {
                MessageBox.Show("Selecione o tipo da figurinha.", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                checkedListBox1.Focus();
                return false;
            }

            return true;
        }

        private Figurinha MontarFigurinha()
        {
            Figurinha figurinha = string.IsNullOrWhiteSpace(_idFigurinha)
                ? new Figurinha()
                : FigurinhaRepositorio.BuscarPorId(_idFigurinha) ?? new Figurinha();

            figurinha.Foto = txtDiretorio.Text.Trim();
            figurinha.Nome = textBox1.Text.Trim();
            figurinha.Selecao = comboBox1.Text.Trim();
            figurinha.Tipo = GetTipoSelecionado();
            figurinha.Obtido = checkBox1.Checked;
            figurinha.Desejado = checkBox2.Checked;

            return figurinha;
        }

        private void LimparCadastro()
        {
            _idFigurinha = null;
            txtDiretorio.Clear();
            pcbImagem.Image = null;
            pcbImagem.ImageLocation = null;
            textBox1.Clear();
            comboBox1.SelectedIndex = -1;
            comboBox1.Text = "";
            MarcarTipo("");
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            btnSalvar.Text = "Salvar";
        }

        private void btnSelecionar_Click_1(object sender, EventArgs e)
        {
            DialogResult retorno = openFileDialog1.ShowDialog();

            if (retorno == DialogResult.OK)
            {
                txtDiretorio.Text = openFileDialog1.FileName;

                pcbImagem.ImageLocation = txtDiretorio.Text;
                pcbImagem.Refresh();
            }
        }

        private void btnRemover_Click_1(object sender, EventArgs e)
        {
            txtDiretorio.Text = "";
            pcbImagem.Image = null;
            pcbImagem.ImageLocation = null;
            pcbImagem.Refresh();
        }

        private void btnSalvar_Click_1(object sender, EventArgs e)
        {
            if (!ValidarCadastro())
                return;

            try
            {
                bool atualizandoCadastro = !string.IsNullOrWhiteSpace(_idFigurinha);
                Figurinha figurinha = MontarFigurinha();
                FigurinhaRepositorio.Salvar(figurinha);
                _idFigurinha = figurinha.Id;

                MessageBox.Show("Figurinha salva com sucesso!", "Informação",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (atualizandoCadastro)
                    Close();
                else
                    LimparCadastro();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Falha ao salvar a figurinha." + Environment.NewLine +
                    "Erro original: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void checkedListBox1_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (e.NewValue != CheckState.Checked)
                return;

            for (int i = 0; i < checkedListBox1.Items.Count; i++)
            {
                if (i != e.Index)
                    checkedListBox1.SetItemChecked(i, false);
            }
        }
    }
}
