using System;
using System.Data;
using System.Windows.Forms;
using Library.ApiClients;

namespace Library
{
    public partial class ManageGenresForm : Form
    {
        private readonly AdminApiClient adminApiClient = new AdminApiClient();
        private string selectedGenreName = "";

        public ManageGenresForm()
        {
            InitializeComponent();
        }

        private async void ManageGenresForm_Load(object sender, EventArgs e)
        {
            await LoadGenresAsync();
        }

        private async System.Threading.Tasks.Task LoadGenresAsync()
        {
            try
            {
                DataTable genresTable = await adminApiClient.GetGenresAsync();

                dgvGenres.DataSource = genresTable;
                dgvGenres.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvGenres.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvGenres.MultiSelect = false;
                dgvGenres.ReadOnly = true;

                if (dgvGenres.Columns.Contains("GenreName"))
                    dgvGenres.Columns["GenreName"].HeaderText = "Жанр";

                if (dgvGenres.Columns.Contains("genreName"))
                    dgvGenres.Columns["genreName"].HeaderText = "Жанр";

                txtGenreName.Clear();
                selectedGenreName = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    $"Помилка при завантаженні жанрів: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private string GetGenreColumnName()
        {
            if (dgvGenres.Columns.Contains("GenreName"))
                return "GenreName";

            if (dgvGenres.Columns.Contains("genreName"))
                return "genreName";

            return null;
        }

        private void dgvGenres_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvGenres.SelectedRows.Count == 0)
                return;

            string columnName = GetGenreColumnName();

            if (columnName == null)
                return;

            object value = dgvGenres.SelectedRows[0].Cells[columnName].Value;

            if (value == null)
                return;

            selectedGenreName = value.ToString();
            txtGenreName.Text = selectedGenreName;
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            string genreName = txtGenreName.Text.Trim();

            if (string.IsNullOrWhiteSpace(genreName))
            {
                MessageBox.Show(this, "Введіть назву жанру.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                await adminApiClient.AddGenreAsync(genreName);

                MessageBox.Show(this, "Жанр успішно додано.", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadGenresAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    $"Помилка при додаванні жанру: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnEdit_Click(object sender, EventArgs e)
        {
            string newGenreName = txtGenreName.Text.Trim();

            if (string.IsNullOrWhiteSpace(selectedGenreName))
            {
                MessageBox.Show(this, "Оберіть жанр для редагування.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(newGenreName))
            {
                MessageBox.Show(this, "Введіть нову назву жанру.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                await adminApiClient.UpdateGenreAsync(selectedGenreName, newGenreName);

                MessageBox.Show(this, "Жанр успішно оновлено.", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadGenresAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    $"Помилка при редагуванні жанру: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(selectedGenreName))
            {
                MessageBox.Show(this, "Оберіть жанр для видалення.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Ви дійсно хочете видалити жанр \"{selectedGenreName}\"?",
                "Підтвердження",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                await adminApiClient.DeleteGenreAsync(selectedGenreName);

                MessageBox.Show(this, "Жанр успішно видалено.", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadGenresAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, 
                    $"Помилка при видаленні жанру: {ex.Message}",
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