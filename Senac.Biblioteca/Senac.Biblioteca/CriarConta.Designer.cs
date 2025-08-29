namespace Senac.Biblioteca
{
    partial class CriarConta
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CriarConta));
            label1 = new Label();
            textBox6 = new TextBox();
            textBox5 = new TextBox();
            labelMatricula = new Label();
            labelNome = new Label();
            textBox2 = new TextBox();
            textBox4 = new TextBox();
            labelEmail = new Label();
            tabelCPF = new Label();
            pictureBox1 = new PictureBox();
            btnSalvar = new Button();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(125, 227);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(466, 54);
            label1.TabIndex = 0;
            label1.Text = "Vamos criar uma conta!";
            // 
            // textBox6
            // 
            textBox6.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            textBox6.Location = new Point(0, 567);
            textBox6.Margin = new Padding(5);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(816, 39);
            textBox6.TabIndex = 21;
            // 
            // textBox5
            // 
            textBox5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            textBox5.Location = new Point(0, 488);
            textBox5.Margin = new Padding(5);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(816, 39);
            textBox5.TabIndex = 20;
            // 
            // labelMatricula
            // 
            labelMatricula.AutoSize = true;
            labelMatricula.BackColor = Color.Transparent;
            labelMatricula.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            labelMatricula.Location = new Point(3, 451);
            labelMatricula.Margin = new Padding(5, 0, 5, 0);
            labelMatricula.Name = "labelMatricula";
            labelMatricula.Size = new Size(117, 32);
            labelMatricula.TabIndex = 19;
            labelMatricula.Text = "Matricula";
            // 
            // labelNome
            // 
            labelNome.AutoSize = true;
            labelNome.BackColor = Color.Transparent;
            labelNome.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            labelNome.Location = new Point(0, 300);
            labelNome.Margin = new Padding(5, 0, 5, 0);
            labelNome.Name = "labelNome";
            labelNome.Size = new Size(80, 32);
            labelNome.TabIndex = 12;
            labelNome.Text = "Nome";
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            textBox2.Location = new Point(0, 337);
            textBox2.Margin = new Padding(5);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(816, 39);
            textBox2.TabIndex = 13;
            // 
            // textBox4
            // 
            textBox4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            textBox4.Location = new Point(0, 407);
            textBox4.Margin = new Padding(5);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(816, 39);
            textBox4.TabIndex = 17;
            textBox4.TextChanged += textBox4_TextChanged;
            // 
            // labelEmail
            // 
            labelEmail.AutoSize = true;
            labelEmail.BackColor = Color.Transparent;
            labelEmail.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            labelEmail.Location = new Point(0, 530);
            labelEmail.Margin = new Padding(5, 0, 5, 0);
            labelEmail.Name = "labelEmail";
            labelEmail.Size = new Size(72, 32);
            labelEmail.TabIndex = 14;
            labelEmail.Text = "Email";
            // 
            // tabelCPF
            // 
            tabelCPF.AutoSize = true;
            tabelCPF.BackColor = Color.Transparent;
            tabelCPF.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            tabelCPF.Location = new Point(0, 370);
            tabelCPF.Margin = new Padding(5, 0, 5, 0);
            tabelCPF.Name = "tabelCPF";
            tabelCPF.Size = new Size(55, 32);
            tabelCPF.TabIndex = 15;
            tabelCPF.Text = "CPF";
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(3, 5);
            pictureBox1.Margin = new Padding(5);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(697, 217);
            pictureBox1.TabIndex = 16;
            pictureBox1.TabStop = false;
            // 
            // btnSalvar
            // 
            btnSalvar.BackColor = Color.OrangeRed;
            btnSalvar.Font = new Font("Segoe UI", 14F);
            btnSalvar.Location = new Point(0, 616);
            btnSalvar.Margin = new Padding(5);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(275, 95);
            btnSalvar.TabIndex = 27;
            btnSalvar.Text = "Criar Conta";
            btnSalvar.UseVisualStyleBackColor = false;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.Transparent;
            button1.Font = new Font("Segoe UI", 14F);
            button1.Location = new Point(0, 744);
            button1.Margin = new Padding(5);
            button1.Name = "button1";
            button1.Size = new Size(132, 46);
            button1.TabIndex = 28;
            button1.Text = "Cancelar";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click_1;
            // 
            // CriarConta
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            BackgroundImage = Properties.Resources.png_capa1;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1285, 1048);
            Controls.Add(label1);
            Controls.Add(button1);
            Controls.Add(btnSalvar);
            Controls.Add(textBox6);
            Controls.Add(pictureBox1);
            Controls.Add(textBox5);
            Controls.Add(textBox2);
            Controls.Add(tabelCPF);
            Controls.Add(labelMatricula);
            Controls.Add(textBox4);
            Controls.Add(labelEmail);
            Controls.Add(labelNome);
            Margin = new Padding(5);
            Name = "CriarConta";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CriarConta";
            WindowState = FormWindowState.Maximized;
            Load += CriarConta_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private TextBox textBox6;
        private TextBox textBox5;
        private Label tabelCPF;
        private Label labelMatricula;
        private Label labelEmail;
        private Label labelNome;
        private TextBox textBox4;
        private TextBox textBox2;
        private PictureBox pictureBox1;
        private Button btnSalvar;
        private Button button1;
    }
}