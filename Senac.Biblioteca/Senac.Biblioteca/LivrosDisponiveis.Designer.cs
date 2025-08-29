namespace Senac.Biblioteca
{
    partial class LivrosDisponiveis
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
            comboBox1 = new ComboBox();
            SuspendLayout();
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Desventuras em Serie: Mau Começo", "Desventuras em Serie: A sala dos répteis", "Desventuras em Serie: O lago das sanguessugas", "Desventuras em Serie: Serraria Baixo-Astral", "Desventuras em Serie: O elevador ersatz", "Desventuras em Serie: A vila dos corvos", "Desventuras em Serie: Hospital Hostil", "Harry Potter e a pedra filosofal", "Harry Potter e a câmara secreta", "harry potter e o prisioneiro de azkaban", "Harry Potter e o Cálice de fogo", "Harry potter e a ordem da fenix", "Harry potter e o Enigma do príncipe", "Harry Potter e as relíquias da morte" });
            comboBox1.Location = new Point(12, 12);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(313, 33);
            comboBox1.TabIndex = 0;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged_1;
            // 
            // LivrosDisponiveis
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.png_capa1;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(991, 801);
            Controls.Add(comboBox1);
            Name = "LivrosDisponiveis";
            Text = "LivrosDisponiveis";
            ResumeLayout(false);
        }

        #endregion

        private ComboBox comboBox1;
    }
}