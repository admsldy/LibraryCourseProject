using System;
using System.Windows.Forms;
using Library.ApiClients;

namespace Library
{
    public partial class LoginForm : Form
    {
        private string TableName;
        private readonly AuthApiClient authApiClient = new AuthApiClient();

        public LoginForm(string tableName)
        {
            InitializeComponent();

            TableName = tableName;
            lblRole.Text = TableName == "Admins" ? "Вхід для Адміністратора" : "Вхід для Бібліотекаря";
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show(this, "Будь ласка, введіть логін.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(this, "Будь ласка, введіть пароль.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string role;

            if (TableName == "Admins")
            {
                role = "Admin";
            }
            else if (TableName == "Librarians")
            {
                role = "Librarian";
            }
            else
            {
                MessageBox.Show(this, "Невідома роль користувача.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                var response = await authApiClient.LoginAsync(role, username, password);

                if (!response.Success)
                {
                    MessageBox.Show(this, response.Message, "Помилка входу", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show(this, "Вхід успішний!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (TableName == "Admins")
                {
                    FormNavigator.Open(this, new AdminForm());
                }
                else if (TableName == "Librarians")
                {
                    FormNavigator.Open(this, new LibrarianForm());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, 
                    $"Помилка підключення до сервера авторизації: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Owner?.Show();
            this.Hide();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}