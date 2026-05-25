using System;
using System.Data;
using System.Windows.Forms;
using Library.ApiClients;

namespace Library
{
    public partial class BookAvailabilityForm : Form
    {
        private readonly ReaderApiClient readerApiClient = new ReaderApiClient();

        public BookAvailabilityForm()
        {
            InitializeComponent();

            cmbGenres.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPublishers.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAuthors.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private async void BookAvailabilityForm_Load(object sender, EventArgs e)
        {
            await LoadGenresAsync();
            await LoadPublishersAsync();
            await LoadAuthorsAsync();
        }

        private async System.Threading.Tasks.Task LoadGenresAsync()
        {
            try
            {
                DataTable genresTable = await readerApiClient.GetGenresForAvailabilityAsync();

                cmbGenres.DataSource = genresTable;
                cmbGenres.DisplayMember = "GenreName";
                cmbGenres.ValueMember = "GenreName";
                cmbGenres.SelectedIndex = -1;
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

        private async System.Threading.Tasks.Task LoadPublishersAsync()
        {
            try
            {
                DataTable publishersTable = await readerApiClient.GetPublishersForAvailabilityAsync();

                cmbPublishers.DataSource = publishersTable;
                cmbPublishers.DisplayMember = "NamePublisher";
                cmbPublishers.ValueMember = "NamePublisher";
                cmbPublishers.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, 
                    $"Помилка при завантаженні видавництв: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async System.Threading.Tasks.Task LoadAuthorsAsync()
        {
            try
            {
                DataTable authorsTable = await readerApiClient.GetAuthorsForAvailabilityAsync();

                cmbAuthors.DataSource = authorsTable;
                cmbAuthors.DisplayMember = "AuthorName";
                cmbAuthors.ValueMember = "AuthorName";
                cmbAuthors.SelectedIndex = -1;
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

        private async System.Threading.Tasks.Task LoadFilteredBooksAsync(string filterType, string filterValue)
        {
            try
            {
                DataTable booksTable = await readerApiClient.GetFilteredBooksAsync(filterType, filterValue);

                dgvBooks.DataSource = booksTable;
                dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvBooks.MultiSelect = false;
                dgvBooks.ReadOnly = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, 
                    $"Помилка при завантаженні книг: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnFilterByGenre_Click(object sender, EventArgs e)
        {
            if (cmbGenres.SelectedValue == null)
            {
                MessageBox.Show(this, "Будь ласка, оберіть жанр.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await LoadFilteredBooksAsync("Genre", cmbGenres.SelectedValue.ToString());
        }

        private async void btnFilterByPublisher_Click(object sender, EventArgs e)
        {
            if (cmbPublishers.SelectedValue == null)
            {
                MessageBox.Show(this, "Будь ласка, оберіть видавництво.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await LoadFilteredBooksAsync("Publisher", cmbPublishers.SelectedValue.ToString());
        }

        private async void btnFilterByAuthor_Click(object sender, EventArgs e)
        {
            if (cmbAuthors.SelectedValue == null)
            {
                MessageBox.Show(this, "Будь ласка, оберіть автора.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await LoadFilteredBooksAsync("Author", cmbAuthors.SelectedValue.ToString());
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