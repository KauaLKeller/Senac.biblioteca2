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
    public partial class AlunosComLivro : Form
    {
        public AlunosComLivro()
        {
            InitializeComponent();
            LoadStudentsWithBooks();
        }



        private void LoadStudentsWithBooks()
        {
            // Aqui você pode implementar a lógica para carregar os alunos que possuem livros emprestados
            using (var context = new SenacBibliotecadb()) // Certifique-se de usar o DbContext correto
            {
                var studentsWithBooks = context.Usuarios
                    .Where(u => u.Emprestimos.Any()) // Supondo que exista uma relação entre Usuários e Livros emprestados
                    .ToList();

                comboBox1.DataSource = studentsWithBooks;
                comboBox1.DisplayMember = "Nome"; // Assuming 'Titulo' is a property of Livro
                comboBox1.ValueMember = "Id";

            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void AlunosComLivro_Load(object sender, EventArgs e)
        {

        }
    }
}


