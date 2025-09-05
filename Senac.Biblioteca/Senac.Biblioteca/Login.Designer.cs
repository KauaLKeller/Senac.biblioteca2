namespace Senac.Biblioteca
{
    partial class Biblioteca
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Biblioteca));
            label2 = new Label();
            button1 = new Button();
            textBox2 = new TextBox();
            labelEmail = new Label();
            tabelCPF = new Label();
            textBox3 = new TextBox();
            btnSalvar = new Button();
            pictureBox1 = new PictureBox();
            label3 = new Label();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(1, 583);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.MaximumSize = new Size(571, 133);
            label2.Name = "label2";
            label2.Size = new Size(422, 55);
            label2.TabIndex = 13;
            label2.Text = "Não tem uma conta?";
            label2.Click += label2_Click_1;
            // 
            // button1
            // 
            button1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            button1.BackColor = Color.FromArgb(50, 124, 192);
            button1.FlatAppearance.BorderColor = Color.Blue;
            button1.Font = new Font("Segoe UI", 15F);
            button1.ForeColor = SystemColors.ControlLightLight;
            button1.Location = new Point(13, 479);
            button1.Margin = new Padding(4, 5, 4, 5);
            button1.Name = "button1";
            button1.Size = new Size(250, 51);
            button1.TabIndex = 14;
            button1.Text = "Entrar";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            textBox2.Location = new Point(13, 414);
            textBox2.Margin = new Padding(4, 5, 4, 5);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(668, 45);
            textBox2.TabIndex = 2;
            // 
            // labelEmail
            // 
            labelEmail.AutoSize = true;
            labelEmail.BackColor = Color.Transparent;
            labelEmail.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            labelEmail.Location = new Point(13, 373);
            labelEmail.Margin = new Padding(4, 0, 4, 0);
            labelEmail.Name = "labelEmail";
            labelEmail.Size = new Size(87, 36);
            labelEmail.TabIndex = 3;
            labelEmail.Text = "Senha";
            labelEmail.Click += label2_Click;
            // 
            // tabelCPF
            // 
            tabelCPF.AutoSize = true;
            tabelCPF.BackColor = Color.Transparent;
            tabelCPF.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            tabelCPF.Location = new Point(13, 282);
            tabelCPF.Margin = new Padding(4, 0, 4, 0);
            tabelCPF.Name = "tabelCPF";
            tabelCPF.Size = new Size(79, 36);
            tabelCPF.TabIndex = 4;
            tabelCPF.Text = "Email";
            // 
            // textBox3
            // 
            textBox3.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            textBox3.Location = new Point(13, 323);
            textBox3.Margin = new Padding(4, 5, 4, 5);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(668, 45);
            textBox3.TabIndex = 5;
            textBox3.TextChanged += textBox3_TextChanged;
            // 
            // btnSalvar
            // 
            btnSalvar.BackColor = Color.FromArgb(106, 154, 225);
            btnSalvar.Font = new Font("Segoe UI", 14F);
            btnSalvar.Location = new Point(23, 643);
            btnSalvar.Margin = new Padding(4, 5, 4, 5);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(249, 117);
            btnSalvar.TabIndex = 10;
            btnSalvar.Text = "Crie uma aqui!";
            btnSalvar.UseVisualStyleBackColor = false;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.FromArgb(247, 181, 6);
            pictureBox1.BackgroundImage = Properties.Resources.png_capa;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(1, 14);
            pictureBox1.Margin = new Padding(4, 5, 4, 5);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(483, 132);
            pictureBox1.TabIndex = 15;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(96, 535);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(73, 48);
            label3.TabIndex = 16;
            label3.Text = "OU";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI Black", 20.3F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(1, 151);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.MaximumSize = new Size(571, 133);
            label1.Name = "label1";
            label1.Size = new Size(470, 110);
            label1.TabIndex = 12;
            label1.Text = "Por favor, confirme o cadastro de sua conta";
            // 
            // Biblioteca
            // 
            AutoScaleDimensions = new SizeF(144F, 144F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoSize = true;
            BackColor = Color.FromArgb(255, 128, 0);
            BackgroundImage = Properties.Resources.png_capa;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1278, 1050);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Controls.Add(button1);
            Controls.Add(btnSalvar);
            Controls.Add(label2);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(labelEmail);
            Controls.Add(tabelCPF);
            Margin = new Padding(2, 4, 2, 4);
            Name = "Biblioteca";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Biblioteca";
            WindowState = FormWindowState.Maximized;
            Load += Biblioteca_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label2;
        private Button button1;
        private TextBox textBox2;
        private Label labelEmail;
        private Label tabelCPF;
        private TextBox textBox3;
        private Button btnSalvar;
        private PictureBox pictureBox1;
        private Label label3;
        private Label label1;
    }
}
