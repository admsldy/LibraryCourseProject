using System;
using System.Data;
using System.Windows.Forms;
using System.Collections.Generic;
using Library.ApiClients;
using Library.Dtos;

namespace Library
{
    public partial class CatalogForm : Form
    {
        private readonly ReaderApiClient readerApiClient = new ReaderApiClient();
        private readonly List<int> selectedBookIds = new List<int>();

        public CatalogForm()
        {
            InitializeComponent();
            LoadCatalog();
        }

        private async void LoadCatalog()
        {
            try
            {
                DataTable catalogTable = await readerApiClient.GetCatalogAsync();
                selectedBookIds.Clear();

                dgvCatalog.DataSource = catalogTable;
                dgvCatalog.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvCatalog.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvCatalog.MultiSelect = true;
                dgvCatalog.ReadOnly = true;
                dgvCatalog.MultiSelect = false;
                dgvCatalog.CellClick -= dgvCatalog_CellClick;
                dgvCatalog.CellClick += dgvCatalog_CellClick;

                string idColumn = FindColumnName("ID", "Id", "id");

                if (idColumn != null)
                {
                    dgvCatalog.Columns[idColumn].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, 
                    $"Помилка при завантаженні каталогу з сервера: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnOrderBook_Click(object sender, EventArgs e)
        {
            if (selectedBookIds.Count == 0)
            {
                MessageBox.Show(this,
                    "Будь ласка, оберіть хоча б одну книгу.",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            string idColumn = FindColumnName("ID", "Id", "id");
            string bookNameColumn = FindColumnName("Назва книги", "назва книги", "BookName", "bookName");

            if (idColumn == null || bookNameColumn == null)
            {
                MessageBox.Show(this, 
                    "Не вдалося визначити колонки ID або назви книги.",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            List<BookRequestBookDto> selectedBooks = new List<BookRequestBookDto>();

            foreach (DataGridViewRow row in dgvCatalog.Rows)
            {
                if (row.Cells[idColumn].Value == null || row.Cells[bookNameColumn].Value == null)
                    continue;

                int bookId = Convert.ToInt32(row.Cells[idColumn].Value);

                if (!selectedBookIds.Contains(bookId))
                    continue;

                string bookName = row.Cells[bookNameColumn].Value.ToString();

                selectedBooks.Add(new BookRequestBookDto
                {
                    BookId = bookId,
                    BookName = bookName
                });
            }

            if (selectedBooks.Count == 0)
            {
                MessageBox.Show(this, 
                    "Не вдалося визначити вибрані книги.",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            CreateBookRequestForm requestForm = new CreateBookRequestForm(selectedBooks);
            FormNavigator.OpenDialog(this, requestForm);
        }

        private string FindColumnName(params string[] possibleNames)
        {
            foreach (string name in possibleNames)
            {
                if (dgvCatalog.Columns.Contains(name))
                    return name;
            }

            return null;
        }

        private void dgvCatalog_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            string idColumn = FindColumnName("ID", "Id", "id");

            if (idColumn == null)
            {
                MessageBox.Show(this, 
                    "Не вдалося визначити ID книги. Перевірте запит каталогу на сервері.",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            DataGridViewRow row = dgvCatalog.Rows[e.RowIndex];

            if (row.Cells[idColumn].Value == null)
                return;

            int bookId = Convert.ToInt32(row.Cells[idColumn].Value);

            if (selectedBookIds.Contains(bookId))
            {
                selectedBookIds.Remove(bookId);
                row.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            }
            else
            {
                selectedBookIds.Add(bookId);
                row.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(194, 185, 182);
            }
        }


        private async void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                LoadCatalog();
                return;
            }

            try
            {
                DataTable catalogTable = await readerApiClient.SearchCatalogAsync(searchText);

                selectedBookIds.Clear();

                dgvCatalog.DataSource = catalogTable;
                dgvCatalog.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvCatalog.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvCatalog.MultiSelect = false;
                dgvCatalog.ReadOnly = true;

                string idColumn = FindColumnName("ID", "Id", "id");

                if (idColumn != null)
                {
                    dgvCatalog.Columns[idColumn].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    $"Помилка при пошуку книг: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnSortByAuthor_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable catalogTable = await readerApiClient.GetCatalogSortedByAuthorAsync();

                selectedBookIds.Clear();

                dgvCatalog.DataSource = catalogTable;
                dgvCatalog.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                string idColumn = FindColumnName("ID", "Id", "id");

                if (idColumn != null)
                {
                    dgvCatalog.Columns[idColumn].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, 
                    $"Помилка при сортуванні за автором: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnSortByGenre_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable catalogTable = await readerApiClient.GetCatalogSortedByGenreAsync();

                selectedBookIds.Clear();

                dgvCatalog.DataSource = catalogTable;
                dgvCatalog.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                string idColumn = FindColumnName("ID", "Id", "id");

                if (idColumn != null)
                {
                    dgvCatalog.Columns[idColumn].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, 
                    $"Помилка при сортуванні за жанром: {ex.Message}",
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

        private void CatalogForm_Load(object sender, EventArgs e)
        {

        }

    }
}