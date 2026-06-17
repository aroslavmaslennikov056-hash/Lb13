using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using PK13.DBContext;

namespace PK13
{
    public partial class FormAddUsers : Form
    {
        public FormAddUsers()
        {
            InitializeComponent();
        }

        ModelEF model = new ModelEF();

        private void FormAddUsers_Load(object sender, EventArgs e)
        {
            BindingSourceRole.DataSource = model.Roles.ToList();
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            Regex reg = new Regex(@"^[A-Z0-9._%+-]+@[A-Z0-9._]+\.[A-Z]{2,6}$", RegexOptions.IgnoreCase);
            if (!reg.IsMatch(emailTextBox.Text))
            {
                MessageBox.Show("Почта не соотверствует требованиям!");
                return;
            }

            if (!passwordTextBox.Text.Equals(passwordTextBox2.Text))
            {
                MessageBox.Show("Пароли не равны!");
                return;
            }

            if (String.IsNullOrEmpty(loginTextBox.Text) ||
                String.IsNullOrEmpty(passwordTextBox.Text) ||
                String.IsNullOrEmpty(passwordTextBox2.Text) ||
                String.IsNullOrEmpty(first_NameTextBox.Text) ||
                String.IsNullOrEmpty(second_NameTextBox.Text) ||
                !PhoneMaskedTextBox.MaskCompleted)
            {
                MessageBox.Show("Заполните все поля");
            }

            Users users = new Users();
            users.ID = 0;
            users.Login = loginTextBox.Text;
            users.Password = passwordTextBox.Text;  
            users.Email = emailTextBox.Text;
            users.Phone = PhoneMaskedTextBox.Text;
            users.First_Name = first_NameTextBox.Text;
            users.Second_Name = second_NameTextBox.Text;
            users.RoleID = (int)roleIDComboBox.SelectedValue;
            users.Gender = radioButtonMan.Checked ? "Мужской" : "Женский";

            try
            {
                model.Users.Add(users);
                model.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            MessageBox.Show("Данные обновлены!");
        }
    }
}
