using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Projeto_AlbumCopa2026
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            button1.BackgroundImage = Properties.Resources.icons8_Help_40px;
            pictureBox1.BackgroundImage = Properties.Resources.download__5_;
            pictureBox1.Image = Properties.Resources.download__5_;
            BackgroundImage = Properties.Resources.baner;
        }
        private void versãoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "AppAlbumCopa2026" + Environment.NewLine +
                Environment.NewLine +
                "Versão 1.0.0.0" + Environment.NewLine +
                "Desenvolvido por: Gabriel Do Amaral Farina e Carlos Vinicius Lopes");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            versãoToolStripMenuItem.PerformClick();
        }

        private void cadastroFigurinhasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CadastroFigurinhas frm = new CadastroFigurinhas();

            frm.ShowDialog();
        }

        private void listagemFigurinhasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ListagemFigurinhas frm = new ListagemFigurinhas();

            frm.ShowDialog();
        }
    }
}
