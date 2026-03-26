using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BookManagerEF;
using BookManagerEF.Models;
using System.Threading.Tasks;
using BookManagerEF.Services;
namespace BookManagerEF
{
    public partial class LoginForm : Form
    {
        private AuthService _service = new AuthService();
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                lblError.Text = "Ошибка: введите логин или пароль!";
                return;
            }
            _service.Login(login, password, this, lblError);
            
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
