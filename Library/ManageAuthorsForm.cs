using System;
using System.Data;
using System.Windows.Forms;
using Library.ApiClients;

namespace Library
{
    public partial class ManageAuthorsForm : Form
    {
        private readonly AdminApiClient adminApiClient = new AdminApiClient();
        private string selectedAuthorName = "";

        public ManageAuthorsForm()
        {
            InitializeComponent();
        }

        private async void ManageAuthorsForm_Load(object sender, EventArgs e)
        {
            await LoadAuthorsAsync();
        }

        private async System.Threading.Tasks.Task LoadAuthorsAsync()
        {
            try
            {
                DataTable authorsTable = await adminApiClient.GetAuthorsAsync();

                dgvAuthors.DataSource = authorsTable;
                dgvAuthors.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvAuthors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvAuthors.MultiSelect = false;
                dgvAuthors.ReadOnly = true;

                if (dgvAuthors.Columns.Contains("AuthorName"))
                    dgvAuthors.Columns["AuthorName"].HeaderText = "Автор";

                if (dgvAuthors.Columns.Contains("authorName"))
                    dgvAuthors.Columns["authorName"].HeaderText = "Автор";

                txtAuthorName.Clear();
                selectedAuthorName = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, 
                    $"Помилка при завантаженні авторів: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private string GetAuthorColumnName()
        {
            if (dgvAuthors.Columns.Contains("AuthorName"))
                return "AuthorName";

            if (dgvAuthors.Columns.Contains("authorName"))
                return "authorName";

            return null;
        }

        private void dgvAuthors_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvAuthors.SelectedRows.Count == 0)
                return;

            string columnName = GetAuthorColumnName();

            if (columnName == null)
                return;

            object value = dgvAuthors.SelectedRows[0].Cells[columnName].Value;

            if (value == null)
                return;

            selectedAuthorName = value.ToString();
            txtAuthorName.Text = selectedAuthorName;
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            string authorName = txtAuthorName.Text.Trim();

            if (string.IsNullOrWhiteSpace(authorName))
            {
                MessageBox.Show(this, "Введіть ім'я автора.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                await adminApiClient.AddAuthorAsync(authorName);

                MessageBox.Show(this, "Автора успішно додано.", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadAuthorsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, 
                    $"Помилка при додаванні автора: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnEdit_Click(object sender, EventArgs e)
        {
            string newAuthorName = txtAuthorName.Text.Trim();

            if (string.IsNullOrWhiteSpace(selectedAuthorName))
            {
                MessageBox.Show(this, "Оберіть автора для редагування.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(newAuthorName))
            {
                MessageBox.Show(this, "Введіть нове ім'я автора.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                await adminApiClient.UpdateAuthorAsync(selectedAuthorName, newAuthorName);

                MessageBox.Show(this, "Автора успішно оновлено.", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadAuthorsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    $"Помилка при редагуванні автора: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(selectedAuthorName))
            {
                MessageBox.Show(this, "Оберіть автора для видалення.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Ви дійсно хочете видалити автора \"{selectedAuthorName}\"?",
                "Підтвердження",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                await adminApiClient.DeleteAuthorAsync(selectedAuthorName);

                MessageBox.Show(this, "Автора успішно видалено.", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadAuthorsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, 
                    $"Помилка при видаленні автора: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Owner?.Show();
            this.Hide();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            if (e.CloseReason == CloseReason.UserClosing)
            {
                Application.Exit();
            }
        }
    }
}