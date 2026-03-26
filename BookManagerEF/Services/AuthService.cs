using BookManagerEF;
using BookManagerEF.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookManagerEF.Services
{
    public class AuthService
    {
        /*public bool Register(string login, string password)
        {
            using (var db = new AppDbContext())
            {
                if (db.Users.Any(u => u.Login == login))
                {
                    return false;
                }
                db.Users.Add(new Models.User { Login = login, Password = password });
                db.SaveChanges();
                return true;
            }
        }*/
        public void Login(string login, string password, Form _this, Label lblError)
        {
            
            using (var db = new AppDbContext())
            {
                var user = db.Users.FirstOrDefault(u => u.Login == login && u.Password == password);
                if (user != null)
                {
                    MainForm main = new MainForm();
                    main.Show();
                    _this.Hide();
                }
                else
                {
                    lblError.Text = "Неверный логин или пароль.";
                }
            }
        }
    }
}
