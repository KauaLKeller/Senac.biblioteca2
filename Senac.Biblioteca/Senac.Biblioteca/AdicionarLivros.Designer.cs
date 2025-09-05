namespace Senac.Biblioteca
{
    partial class AdicionarLivros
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
            components = new System.ComponentModel.Container();
            textBox1 = new TextBox();
            btnsalvar = new Button();
            livroBindingSource = new BindingSource(components);
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            ((System.ComponentModel.ISupportInitialize)livroBindingSource).BeginInit();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(12, 12);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(313, 31);
            textBox1.TabIndex = 1;
            textBox1.Text = "nome livro";
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // btnsalvar
            // 
            btnsalvar.Location = new Point(12, 106);
            btnsalvar.Name = "btnsalvar";
            btnsalvar.Size = new Size(138, 55);
            btnsalvar.TabIndex = 2;
            btnsalvar.Text = "salvar";
            btnsalvar.UseVisualStyleBackColor = true;
            btnsalvar.Click += btnsalvar_Click;
            // 
            // livroBindingSource
            // 
            livroBindingSource.DataSource = typeof(Livro);
            // 
            // textBox2
            // 
            textBox2.Location = new Point(658, 12);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(313, 31);
            textBox2.TabIndex = 3;
            textBox2.Text = "genero";
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(339, 12);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(313, 31);
            textBox3.TabIndex = 4;
            textBox3.Text = "nome autor";
            textBox3.TextChanged += textBox3_TextChanged;
            // 
            // AdicionarLivros
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.png_capa1;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1002, 801);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(btnsalvar);
            Controls.Add(textBox1);
            Name = "AdicionarLivros";
            Text = "LivrosDisponiveis";
            ((System.ComponentModel.ISupportInitialize)livroBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox textBox1;
        private Button btnsalvar;
        private BindingSource livroBindingSource;
        private TextBox textBox2;
        private TextBox textBox3;
    }
}