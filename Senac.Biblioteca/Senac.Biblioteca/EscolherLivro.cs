using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace Senac.Biblioteca
{
    public partial class EscolherLivro : Form
    {
        public EscolherLivro()
        {
            InitializeComponent();
            LoadBooks();
        }
        private void LoadBooks()
        {
            using (var context = new SenacBibliotecadb()) // Corrected to use the proper DbContext class
            {
                var books = context.Livros.ToList(); // Ensure Livros is of type DbSet<Livro>
                comboBox1.DataSource = books;
                comboBox1.DisplayMember = "Titulo"; // Assuming 'Titulo' is a property of Livro
                comboBox1.ValueMember = "Id"; // Assuming 'Id' is a property of Livro

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }
}