namespace Senac.Biblioteca
{
    partial class AposLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AposLogin));
            pictureBox1 = new PictureBox();
            button3 = new Button();
            button2 = new Button();
            btnAdicionarLivro = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(482, 119);
            pictureBox1.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(48, 107, 197);
            button3.Location = new Point(105, 279);
            button3.Name = "button3";
            button3.Size = new Size(222, 122);
            button3.TabIndex = 3;
            button3.Text = "Livros disponíveis";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.DarkSeaGreen;
            button2.Location = new Point(785, 279);
            button2.Name = "button2";
            button2.Size = new Size(222, 122);
            button2.TabIndex = 4;
            button2.Text = "Alunos com livros (somente admins)";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click_1;
            // 
            // btnAdicionarLivro
            // 
            btnAdicionarLivro.BackColor = Color.FromArgb(192, 255, 192);
            btnAdicionarLivro.Location = new Point(441, 279);
            btnAdicionarLivro.Name = "btnAdicionarLivro";
            btnAdicionarLivro.Size = new Size(222, 122);
            btnAdicionarLivro.TabIndex = 5;
            btnAdicionarLivro.Text = "Salvar novos livros (somente admins)";
            btnAdicionarLivro.UseVisualStyleBackColor = false;
            btnAdicionarLivro.Click += btnAdicionarLivro_Click;
            // 
            // AposLogin
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            BackgroundImage = Properties.Resources.png_capa;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1154, 597);
            Controls.Add(btnAdicionarLivro);
            Controls.Add(button2);
            Controls.Add(button3);
            Controls.Add(pictureBox1);
            Margin = new Padding(4, 5, 4, 5);
            Name = "AposLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AposLogin";
            Load += AposLogin_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Button button3;
        private Button button2;
        private Button btnAdicionarLivro;
    }
}