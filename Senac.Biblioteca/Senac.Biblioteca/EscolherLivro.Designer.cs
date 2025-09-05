using System;
using System.Linq;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Senac.Biblioteca
{
    public partial class EscolherLivro : Form
    {
        private System.Windows.Forms.ComboBox comboBox1; // Alterado para o tipo correto

        public EscolherLivro(Usuario usuario)
        {
            InitializeComponent(); // Certifique-se de que o método InitializeComponent é chamado
            this.Load += EscolherLivro_Load; // garante que o evento seja chamado
        }

        private void InitializeComponent()
        {
            comboBox1 = new System.Windows.Forms.ComboBox();
            button1 = new System.Windows.Forms.Button();
            button2 = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(12, 12);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(442, 33);
            comboBox1.TabIndex = 0;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(128, 128, 255);
            button1.Location = new Point(12, 78);
            button1.Name = "button1";
            button1.Size = new Size(176, 60);
            button1.TabIndex = 1;
            button1.Text = "Escolher livro";
            button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(255, 128, 0);
            button2.Location = new Point(12, 364);
            button2.Name = "button2";
            button2.Size = new Size(157, 50);
            button2.TabIndex = 2;
            button2.Text = "Voltar";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // EscolherLivro
            // 
            BackgroundImage = Properties.Resources.png_capa1;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1292, 473);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(comboBox1);
            Name = "EscolherLivro";
            Text = "Escolher Livro";
            ResumeLayout(false);
        }

        private void EscolherLivro_Load(object sender, EventArgs e)
        {
            using (var db = new SenacBibliotecadb())
            {
                var livros = db.Livros.ToList();

                comboBox1.DataSource = livros;
                comboBox1.DisplayMember = "Titulo";
                comboBox1.ValueMember = "Id";
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue != null && comboBox1.SelectedValue is int)
            {
                int livroId = (int)comboBox1.SelectedValue;
                MessageBox.Show($"Livro selecionado ID: {livroId}");
            }
            else if (comboBox1.SelectedItem is Livro livro)
            {
                //MessageBox.Show($"Livro selecionado: {livro.Titulo} (ID: {livro.Id})");
            }
        }
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
    }
}