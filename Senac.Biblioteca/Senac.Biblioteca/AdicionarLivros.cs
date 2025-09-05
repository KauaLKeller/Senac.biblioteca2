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
    public partial class AdicionarLivros : Form
    {
        public AdicionarLivros()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            AdicionarLivros adicionarlivros = new AdicionarLivros();
        }

        private void btnsalvar_Click(object sender, EventArgs e)
        {
            var livro = new Livro();
            livro.Titulo = textBox1.Text;
            livro.Autor = textBox2.Text;
            livro.Genero = textBox3.Text;
            try
            {
                using (var db = new SenacBibliotecadb())
                {
                    db.Livros.Add(livro);

                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao tentar salvar o livro");
            }

            MessageBox.Show("Livro salvo com sucesso");

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            var livro = new Livro();
            livro.Autor = textBox2.Text;
            using (var db = new SenacBibliotecadb())
            {
                db.Livros.Add(livro);
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            var livro = new Livro();
            livro.Genero = textBox3.Text;
            using (var db = new SenacBibliotecadb())
            {
                db.Livros.Add(livro);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
