namespace Senac.Biblioteca
{
    partial class AlunosComLivro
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
            comboBox1 = new ComboBox();
            emprestimoBindingSource = new BindingSource(components);
            usuarioBindingSource = new BindingSource(components);
            ((System.ComponentModel.ISupportInitialize)emprestimoBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)usuarioBindingSource).BeginInit();
            SuspendLayout();
            // 
            // comboBox1
            // 
            comboBox1.DataSource = emprestimoBindingSource;
            comboBox1.DropDownStyle = ComboBoxStyle.Simple;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(28, 30);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(336, 258);
            comboBox1.TabIndex = 0;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // emprestimoBindingSource
            // 
            emprestimoBindingSource.DataSource = typeof(Emprestimo);
            // 
            // usuarioBindingSource
            // 
            usuarioBindingSource.DataSource = typeof(Usuario);
            // 
            // AlunosComLivro
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.png_capa1;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1308, 619);
            Controls.Add(comboBox1);
            Name = "AlunosComLivro";
            Text = "AlunosComLivro";
            Load += AlunosComLivro_Load;
            ((System.ComponentModel.ISupportInitialize)emprestimoBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)usuarioBindingSource).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ComboBox comboBox1;
        private BindingSource usuarioBindingSource;
        private BindingSource emprestimoBindingSource;
    }
}