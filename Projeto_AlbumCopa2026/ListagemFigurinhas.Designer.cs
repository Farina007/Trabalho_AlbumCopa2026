namespace Projeto_AlbumCopa2026
{
    partial class ListagemFigurinhas
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ListagemFigurinhas));
            this.lblPesquisar = new System.Windows.Forms.Label();
            this.txtFiltro = new System.Windows.Forms.TextBox();
            this.chkFiltroObtidas = new System.Windows.Forms.CheckBox();
            this.chkFiltroDesejadas = new System.Windows.Forms.CheckBox();
            this.btnFiltrar = new System.Windows.Forms.Button();
            this.lblCadastradas = new System.Windows.Forms.Label();
            this.lstRegistro = new System.Windows.Forms.ListBox();
            this.panelDivisor = new System.Windows.Forms.Panel();
            this.lblNome = new System.Windows.Forms.Label();
            this.txtNome = new System.Windows.Forms.TextBox();
            this.lblSelecao = new System.Windows.Forms.Label();
            this.txtSelecao = new System.Windows.Forms.TextBox();
            this.lblRaridade = new System.Windows.Forms.Label();
            this.txtRaridade = new System.Windows.Forms.TextBox();
            this.chkObtida = new System.Windows.Forms.CheckBox();
            this.chkDesejada = new System.Windows.Forms.CheckBox();
            this.lblAlterarStatus = new System.Windows.Forms.Label();
            this.btnObtida = new System.Windows.Forms.Button();
            this.btnDesejada = new System.Windows.Forms.Button();
            this.btnExcluir = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.pcbImagem = new System.Windows.Forms.PictureBox();
            this.btnVisualizar = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbImagem)).BeginInit();
            this.SuspendLayout();
            // 
            // lblPesquisar
            // 
            this.lblPesquisar.AutoSize = true;
            this.lblPesquisar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPesquisar.Location = new System.Drawing.Point(12, 73);
            this.lblPesquisar.Name = "lblPesquisar";
            this.lblPesquisar.Size = new System.Drawing.Size(160, 22);
            this.lblPesquisar.TabIndex = 1;
            this.lblPesquisar.Text = "Pesquisar por filtro";
            // 
            // txtFiltro
            // 
            this.txtFiltro.Location = new System.Drawing.Point(16, 98);
            this.txtFiltro.Name = "txtFiltro";
            this.txtFiltro.Size = new System.Drawing.Size(360, 22);
            this.txtFiltro.TabIndex = 3;
            this.txtFiltro.TextChanged += new System.EventHandler(this.filtro_TextChanged);
            // 
            // chkFiltroObtidas
            // 
            this.chkFiltroObtidas.AutoSize = true;
            this.chkFiltroObtidas.Location = new System.Drawing.Point(404, 98);
            this.chkFiltroObtidas.Name = "chkFiltroObtidas";
            this.chkFiltroObtidas.Size = new System.Drawing.Size(69, 20);
            this.chkFiltroObtidas.TabIndex = 4;
            this.chkFiltroObtidas.Text = "Obtida";
            this.chkFiltroObtidas.UseVisualStyleBackColor = true;
            this.chkFiltroObtidas.CheckedChanged += new System.EventHandler(this.filtro_CheckedChanged);
            // 
            // chkFiltroDesejadas
            // 
            this.chkFiltroDesejadas.AutoSize = true;
            this.chkFiltroDesejadas.Location = new System.Drawing.Point(478, 98);
            this.chkFiltroDesejadas.Name = "chkFiltroDesejadas";
            this.chkFiltroDesejadas.Size = new System.Drawing.Size(89, 20);
            this.chkFiltroDesejadas.TabIndex = 5;
            this.chkFiltroDesejadas.Text = "Desejada";
            this.chkFiltroDesejadas.UseVisualStyleBackColor = true;
            this.chkFiltroDesejadas.CheckedChanged += new System.EventHandler(this.filtro_CheckedChanged);
            // 
            // btnFiltrar
            // 
            this.btnFiltrar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFiltrar.Location = new System.Drawing.Point(598, 88);
            this.btnFiltrar.Name = "btnFiltrar";
            this.btnFiltrar.Size = new System.Drawing.Size(111, 38);
            this.btnFiltrar.TabIndex = 6;
            this.btnFiltrar.Text = "Pesquisar";
            this.btnFiltrar.UseVisualStyleBackColor = true;
            this.btnFiltrar.Click += new System.EventHandler(this.btnFiltrar_Click);
            // 
            // lblCadastradas
            // 
            this.lblCadastradas.AutoSize = true;
            this.lblCadastradas.Location = new System.Drawing.Point(13, 130);
            this.lblCadastradas.Name = "lblCadastradas";
            this.lblCadastradas.Size = new System.Drawing.Size(148, 16);
            this.lblCadastradas.TabIndex = 7;
            this.lblCadastradas.Text = "Figurinhas cadastradas";
            // 
            // lstRegistro
            // 
            this.lstRegistro.FormattingEnabled = true;
            this.lstRegistro.ItemHeight = 16;
            this.lstRegistro.Location = new System.Drawing.Point(16, 149);
            this.lstRegistro.Name = "lstRegistro";
            this.lstRegistro.Size = new System.Drawing.Size(551, 116);
            this.lstRegistro.TabIndex = 8;
            this.lstRegistro.SelectedIndexChanged += new System.EventHandler(this.lstRegistro_SelectedIndexChanged);
            // 
            // panelDivisor
            // 
            this.panelDivisor.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panelDivisor.Location = new System.Drawing.Point(0, 280);
            this.panelDivisor.Name = "panelDivisor";
            this.panelDivisor.Size = new System.Drawing.Size(828, 1);
            this.panelDivisor.TabIndex = 9;
            // 
            // lblNome
            // 
            this.lblNome.AutoSize = true;
            this.lblNome.Location = new System.Drawing.Point(13, 301);
            this.lblNome.Name = "lblNome";
            this.lblNome.Size = new System.Drawing.Size(47, 16);
            this.lblNome.TabIndex = 12;
            this.lblNome.Text = "Nome:";
            // 
            // txtNome
            // 
            this.txtNome.Location = new System.Drawing.Point(16, 320);
            this.txtNome.Name = "txtNome";
            this.txtNome.ReadOnly = true;
            this.txtNome.Size = new System.Drawing.Size(282, 22);
            this.txtNome.TabIndex = 13;
            // 
            // lblSelecao
            // 
            this.lblSelecao.AutoSize = true;
            this.lblSelecao.Location = new System.Drawing.Point(13, 355);
            this.lblSelecao.Name = "lblSelecao";
            this.lblSelecao.Size = new System.Drawing.Size(61, 16);
            this.lblSelecao.TabIndex = 14;
            this.lblSelecao.Text = "Seleção:";
            // 
            // txtSelecao
            // 
            this.txtSelecao.Location = new System.Drawing.Point(16, 374);
            this.txtSelecao.Name = "txtSelecao";
            this.txtSelecao.ReadOnly = true;
            this.txtSelecao.Size = new System.Drawing.Size(282, 22);
            this.txtSelecao.TabIndex = 15;
            // 
            // lblRaridade
            // 
            this.lblRaridade.AutoSize = true;
            this.lblRaridade.Location = new System.Drawing.Point(13, 418);
            this.lblRaridade.Name = "lblRaridade";
            this.lblRaridade.Size = new System.Drawing.Size(67, 16);
            this.lblRaridade.TabIndex = 16;
            this.lblRaridade.Text = "Raridade:";
            // 
            // txtRaridade
            // 
            this.txtRaridade.Location = new System.Drawing.Point(16, 437);
            this.txtRaridade.Name = "txtRaridade";
            this.txtRaridade.ReadOnly = true;
            this.txtRaridade.Size = new System.Drawing.Size(282, 22);
            this.txtRaridade.TabIndex = 17;
            // 
            // chkObtida
            // 
            this.chkObtida.AutoSize = true;
            this.chkObtida.Enabled = false;
            this.chkObtida.Location = new System.Drawing.Point(16, 483);
            this.chkObtida.Name = "chkObtida";
            this.chkObtida.Size = new System.Drawing.Size(69, 20);
            this.chkObtida.TabIndex = 18;
            this.chkObtida.Text = "Obtida";
            this.chkObtida.UseVisualStyleBackColor = true;
            // 
            // chkDesejada
            // 
            this.chkDesejada.AutoSize = true;
            this.chkDesejada.Enabled = false;
            this.chkDesejada.Location = new System.Drawing.Point(91, 483);
            this.chkDesejada.Name = "chkDesejada";
            this.chkDesejada.Size = new System.Drawing.Size(89, 20);
            this.chkDesejada.TabIndex = 19;
            this.chkDesejada.Text = "Desejada";
            this.chkDesejada.UseVisualStyleBackColor = true;
            // 
            // lblAlterarStatus
            // 
            this.lblAlterarStatus.AutoSize = true;
            this.lblAlterarStatus.Location = new System.Drawing.Point(42, 530);
            this.lblAlterarStatus.Name = "lblAlterarStatus";
            this.lblAlterarStatus.Size = new System.Drawing.Size(84, 16);
            this.lblAlterarStatus.TabIndex = 20;
            this.lblAlterarStatus.Text = "Alterar status";
            // 
            // btnObtida
            // 
            this.btnObtida.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnObtida.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnObtida.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnObtida.ForeColor = System.Drawing.Color.White;
            this.btnObtida.Location = new System.Drawing.Point(16, 560);
            this.btnObtida.Name = "btnObtida";
            this.btnObtida.Size = new System.Drawing.Size(58, 44);
            this.btnObtida.TabIndex = 21;
            this.btnObtida.Text = "✓";
            this.btnObtida.UseVisualStyleBackColor = false;
            this.btnObtida.Click += new System.EventHandler(this.btnObtida_Click);
            // 
            // btnDesejada
            // 
            this.btnDesejada.BackColor = System.Drawing.Color.White;
            this.btnDesejada.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDesejada.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDesejada.ForeColor = System.Drawing.Color.Red;
            this.btnDesejada.Location = new System.Drawing.Point(91, 560);
            this.btnDesejada.Name = "btnDesejada";
            this.btnDesejada.Size = new System.Drawing.Size(58, 44);
            this.btnDesejada.TabIndex = 22;
            this.btnDesejada.Text = "♡";
            this.btnDesejada.UseVisualStyleBackColor = false;
            this.btnDesejada.Click += new System.EventHandler(this.btnDesejada_Click);
            // 
            // btnExcluir
            // 
            this.btnExcluir.BackColor = System.Drawing.Color.Red;
            this.btnExcluir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExcluir.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExcluir.Location = new System.Drawing.Point(195, 567);
            this.btnExcluir.Name = "btnExcluir";
            this.btnExcluir.Size = new System.Drawing.Size(103, 37);
            this.btnExcluir.TabIndex = 23;
            this.btnExcluir.Text = "Excluir";
            this.btnExcluir.UseVisualStyleBackColor = false;
            this.btnExcluir.Click += new System.EventHandler(this.btnExcluir_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.MidnightBlue;
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(828, 72);
            this.panel1.TabIndex = 24;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::Projeto_AlbumCopa2026.Properties.Resources.Copa_Do_Mundo_FIFA_2026___Kit_Com_12_Envelopes___Panini_removebg_preview;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(178, -11);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(97, 103);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label1.Location = new System.Drawing.Point(268, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(355, 38);
            this.label1.TabIndex = 0;
            this.label1.Text = "Listagem de Figurinhas";
            // 
            // pcbImagem
            // 
            this.pcbImagem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pcbImagem.Location = new System.Drawing.Point(429, 301);
            this.pcbImagem.Name = "pcbImagem";
            this.pcbImagem.Size = new System.Drawing.Size(339, 325);
            this.pcbImagem.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pcbImagem.TabIndex = 11;
            this.pcbImagem.TabStop = false;
            // 
            // btnVisualizar
            // 
            this.btnVisualizar.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnVisualizar.BackgroundImage = global::Projeto_AlbumCopa2026.Properties.Resources.Shoes_removebg_preview;
            this.btnVisualizar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnVisualizar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVisualizar.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnVisualizar.Location = new System.Drawing.Point(745, 88);
            this.btnVisualizar.Name = "btnVisualizar";
            this.btnVisualizar.Size = new System.Drawing.Size(71, 58);
            this.btnVisualizar.TabIndex = 10;
            this.btnVisualizar.UseVisualStyleBackColor = false;
            this.btnVisualizar.Click += new System.EventHandler(this.btnVisualizar_Click);
            // 
            // ListagemFigurinhas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(828, 638);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnExcluir);
            this.Controls.Add(this.btnDesejada);
            this.Controls.Add(this.btnObtida);
            this.Controls.Add(this.lblAlterarStatus);
            this.Controls.Add(this.chkDesejada);
            this.Controls.Add(this.chkObtida);
            this.Controls.Add(this.txtRaridade);
            this.Controls.Add(this.lblRaridade);
            this.Controls.Add(this.txtSelecao);
            this.Controls.Add(this.lblSelecao);
            this.Controls.Add(this.txtNome);
            this.Controls.Add(this.lblNome);
            this.Controls.Add(this.pcbImagem);
            this.Controls.Add(this.btnVisualizar);
            this.Controls.Add(this.panelDivisor);
            this.Controls.Add(this.lstRegistro);
            this.Controls.Add(this.lblCadastradas);
            this.Controls.Add(this.btnFiltrar);
            this.Controls.Add(this.chkFiltroDesejadas);
            this.Controls.Add(this.chkFiltroObtidas);
            this.Controls.Add(this.txtFiltro);
            this.Controls.Add(this.lblPesquisar);
            this.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "ListagemFigurinhas";
            this.Text = "frmListFigurinha";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbImagem)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblPesquisar;
        private System.Windows.Forms.TextBox txtFiltro;
        private System.Windows.Forms.CheckBox chkFiltroObtidas;
        private System.Windows.Forms.CheckBox chkFiltroDesejadas;
        private System.Windows.Forms.Button btnFiltrar;
        private System.Windows.Forms.Label lblCadastradas;
        private System.Windows.Forms.ListBox lstRegistro;
        private System.Windows.Forms.Panel panelDivisor;
        private System.Windows.Forms.Button btnVisualizar;
        private System.Windows.Forms.PictureBox pcbImagem;
        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.Label lblSelecao;
        private System.Windows.Forms.TextBox txtSelecao;
        private System.Windows.Forms.Label lblRaridade;
        private System.Windows.Forms.TextBox txtRaridade;
        private System.Windows.Forms.CheckBox chkObtida;
        private System.Windows.Forms.CheckBox chkDesejada;
        private System.Windows.Forms.Label lblAlterarStatus;
        private System.Windows.Forms.Button btnObtida;
        private System.Windows.Forms.Button btnDesejada;
        private System.Windows.Forms.Button btnExcluir;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}
