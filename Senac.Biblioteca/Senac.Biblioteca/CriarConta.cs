using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Senac.Biblioteca
{
    public partial class CriarConta : Form
    {
        public CriarConta()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            var usuario = new Usuario();
            usuario.Nome = textBox2.Text;
            usuario.Email = textBox6.Text;
            usuario.Cpf = textBox5.Text;
            usuario.Senha = textBox1.Text;
            usuario.Tipo = comboBox1.Text;
            try
            {
                using (var db = new SenacBibliotecadb())
                {
                    db.Usuarios.Add(usuario);
                    db.SaveChanges();
                    MessageBox.Show("Usuário salvo com sucesso");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao tentar salvar o usuário");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (MessageBox.Show("Deseja realmente sair?", "Sair", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
            else if (DialogResult.No == DialogResult.No)
            {
                //nada
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
