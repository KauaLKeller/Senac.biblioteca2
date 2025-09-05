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
    public partial class AposLogin : Form
    {
        public AposLogin(Usuario usu)
        {
            usuario = usu;
            InitializeComponent();
        }

        public AposLogin()
        {
        }

        public Usuario usuario;



        private void AposLogin_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            EscolherLivro escolherLivro = new EscolherLivro();
            escolherLivro.Show();
        }

        private void btnAdicionarLivro_Click(object sender, EventArgs e)
        {
            if (usuario.Tipo != "administrador")
            {
                MessageBox.Show("Acesso negado. Você não tem permissão para adicionar livros.");
                return;
            }
            else if (usuario.Tipo == "administrador")
            {
                MessageBox.Show("Acesso permitido. Você pode adicionar livros.");
            }
            AdicionarLivros adicionarlivros = new AdicionarLivros();
            adicionarlivros.Show();
            this.Hide();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            if (usuario.Tipo != "administrador")
            {
                MessageBox.Show("Acesso negado. Você não tem permissão para adicionar livros.");
                return;
            }
            else if (usuario.Tipo == "administrador")
            {
                MessageBox.Show("Acesso permitido. Você pode adicionar livros.");
            }
            AlunosComLivro alunosComLivro = new AlunosComLivro();
            alunosComLivro.Show();
            this.Hide();
        }
    }
}
