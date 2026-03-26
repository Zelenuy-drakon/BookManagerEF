using BookManagerEF.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BookManagerEF
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
        private void LoadBooks()
        {
            using (var context = new AppDbContext())
            {
                var books = context.Books.ToList();
                dgvBooks.DataSource = books;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string title = txtTitle.Text.Trim();
            if (string.IsNullOrEmpty(title))
            {
                MessageBox.Show("Введите название.");
                return;
            }
            var book = new Book
            {
                Title = title,
                Author = txtAuthor.Text.Trim(),
                Year = Convert.ToInt32(numYear.Text)
            };
            using (var context = new AppDbContext())
            {
                context.Books.Add(book);
                context.SaveChanges();
            }
            LoadBooks();
            // Очистка полей
            txtTitle.Clear();
            txtAuthor.Clear();
            numYear.Text = "2000";
        }
    }
}
