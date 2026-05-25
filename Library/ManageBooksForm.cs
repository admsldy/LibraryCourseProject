using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Library.ApiClients;
using Library.Dtos;

namespace Library
{
    public partial class ManageBooksForm : Form
    {
        private readonly AdminApiClient adminApiClient = new AdminApiClient();

        private int selectedBookId = 0;
        private bool isLoading = false;

        public ManageBooksForm()
        {
            InitializeComponent();

            cmbPublisher.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAuthor.DropDownStyle = ComboBoxStyle.DropDownList;

            dgvBooks.SelectionChanged += dgvBooks_SelectionChanged;
        }

        private async void ManageBooksForm_Load(object sender, EventArgs e)
        {
            await LoadAllDataAsync();
        }

        private async System.Threading.Tasks.Task LoadAllDataAsync()
        {
            isLoading = true;

            await LoadBooksAsync();
            await LoadAuthorsAsync();
            await LoadGenresAsync();
            await LoadPublishersAsync();

            ClearInputFields();

            isLoading = false;
        }

        private async System.Threading.Tasks.Task LoadBooksAsync()
        {
            try
            {
                DataTable booksTable = await adminApiClient.GetBooksAsync();

                dgvBooks.DataSource = booksTable;

                string idColumn = FindColumnName("ID", "id", "IdLibraryBook", "idLibraryBook");

                if (idColumn != null)
                    dgvBooks.Columns[idColumn].Visible = false;

                dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvBooks.MultiSelect = false;
                dgvBooks.ReadOnly = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    $"Помилка при завантаженні книг із сервера: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async System.Threading.Tasks.Task LoadAuthorsAsync()
        {
            try
            {
                DataTable authorsTable = await adminApiClient.GetAuthorsAsync();

                cmbAuthor.Items.Clear();

                foreach (DataRow row in authorsTable.Rows)
                {
                    string authorName = row["AuthorName"].ToString();
                    cmbAuthor.Items.Add(authorName);
                }

                cmbAuthor.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, 
                    $"Помилка при завантаженні авторів із сервера: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async System.Threading.Tasks.Task LoadGenresAsync()
        {
            try
            {
                DataTable genresTable = await adminApiClient.GetGenresAsync();

                clbGenres.Items.Clear();

                foreach (DataRow row in genresTable.Rows)
                {
                    string genreName = row["GenreName"].ToString();
                    clbGenres.Items.Add(genreName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    $"Помилка при завантаженні жанрів із сервера: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async System.Threading.Tasks.Task LoadPublishersAsync()
        {
            try
            {
                DataTable publishersTable = await adminApiClient.GetPublishersAsync();

                cmbPublisher.DataSource = publishersTable;
                cmbPublisher.DisplayMember = "NamePublisher";
                cmbPublisher.ValueMember = "NamePublisher";
                cmbPublisher.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    $"Помилка при завантаженні видавництв із сервера: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private string FindColumnName(params string[] possibleNames)
        {
            foreach (string name in possibleNames)
            {
                if (dgvBooks.Columns.Contains(name))
                    return name;
            }

            return null;
        }

        private async void dgvBooks_SelectionChanged(object sender, EventArgs e)
        {
            if (isLoading)
                return;

            if (dgvBooks.SelectedRows.Count == 0)
                return;

            string idColumn = FindColumnName("ID", "id", "IdLibraryBook", "idLibraryBook");

            if (idColumn == null)
                return;

            object value = dgvBooks.SelectedRows[0].Cells[idColumn].Value;

            if (value == null)
                return;

            selectedBookId = Convert.ToInt32(value);

            await LoadSelectedBookDetailsAsync(selectedBookId);
        }

        private async System.Threading.Tasks.Task LoadSelectedBookDetailsAsync(int bookId)
        {
            try
            {
                BookDetailsDto book = await adminApiClient.GetBookDetailsAsync(bookId);

                if (book == null)
                    return;

                txtBookName.Text = book.BookName;
                cmbPublisher.SelectedValue = book.PublisherName;
                txtYear.Text = book.PublicationYear.ToString();
                txtPages.Text = book.Pages.ToString();
                txtPrice.Text = book.Price.ToString();
                txtCopies.Text = book.CopiesNumber.ToString();

                lstAuthors.Items.Clear();

                foreach (string author in book.Authors)
                {
                    lstAuthors.Items.Add(author);
                }

                for (int i = 0; i < clbGenres.Items.Count; i++)
                {
                    string genre = clbGenres.Items[i].ToString();
                    clbGenres.SetItemChecked(i, book.Genres.Contains(genre));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    $"Помилка при завантаженні деталей книги: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private List<string> GetSelectedGenres()
        {
            List<string> genres = new List<string>();

            foreach (var item in clbGenres.CheckedItems)
            {
                genres.Add(item.ToString());
            }

            return genres;
        }

        private List<string> GetSelectedAuthors()
        {
            List<string> authors = new List<string>();

            foreach (var item in lstAuthors.Items)
            {
                authors.Add(item.ToString());
            }

            return authors;
        }

        private BookDto BuildBookDto()
        {
            return new BookDto
            {
                BookName = txtBookName.Text.Trim(),
                PublisherName = cmbPublisher.Text.Trim(),
                PublicationYear = txtYear.Text.Trim(),
                Pages = txtPages.Text.Trim(),
                Price = txtPrice.Text.Trim(),
                CopiesNumber = txtCopies.Text.Trim(),
                Genres = GetSelectedGenres(),
                Authors = GetSelectedAuthors()
            };
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                BookDto dto = BuildBookDto();

                await adminApiClient.AddBookAsync(dto);

                MessageBox.Show(this,
                    "Книга успішно додана.",
                    "Успіх",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                await LoadBooksAsync();
                ClearInputFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, 
                    $"Помилка при додаванні книги: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnEdit_Click(object sender, EventArgs e)
        {
            if (selectedBookId == 0)
            {
                MessageBox.Show(this, 
                    "Будь ласка, оберіть книгу для редагування.",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                BookDto dto = BuildBookDto();

                await adminApiClient.UpdateBookAsync(selectedBookId, dto);

                MessageBox.Show(this, 
                    "Книга успішно оновлена.",
                    "Успіх",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                await LoadBooksAsync();
                ClearInputFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, 
                    $"Помилка при редагуванні книги: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedBookId == 0)
            {
                MessageBox.Show(this, 
                    "Будь ласка, оберіть книгу для видалення.",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(this, 
                "Ви дійсно хочете видалити цю книгу?",
                "Підтвердження",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                await adminApiClient.DeleteBookAsync(selectedBookId);

                MessageBox.Show(this, 
                    "Книга успішно видалена.",
                    "Успіх",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                await LoadBooksAsync();
                ClearInputFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, 
                    $"Помилка при видаленні книги: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ClearInputFields()
        {
            selectedBookId = 0;

            txtBookName.Clear();
            cmbPublisher.SelectedIndex = -1;
            cmbAuthor.SelectedIndex = -1;
            txtYear.Clear();
            txtPages.Clear();
            txtPrice.Clear();
            txtCopies.Clear();

            lstAuthors.Items.Clear();

            for (int i = 0; i < clbGenres.Items.Count; i++)
            {
                clbGenres.SetItemChecked(i, false);
            }

            dgvBooks.ClearSelection();
        }

        private void btnAddAuthor_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(cmbAuthor.Text) && !lstAuthors.Items.Contains(cmbAuthor.Text))
            {
                lstAuthors.Items.Add(cmbAuthor.Text);
            }
        }

        private void lstAuthors_DoubleClick(object sender, EventArgs e)
        {
            if (lstAuthors.SelectedItem != null)
            {
                lstAuthors.Items.Remove(lstAuthors.SelectedItem);
            }
        }

        private void btnRemoveAuthor_Click(object sender, EventArgs e)
        {
            var selectedItems = lstAuthors.SelectedItems.Cast<string>().ToList();

            foreach (var item in selectedItems)
            {
                lstAuthors.Items.Remove(item);
            }

            if (lstAuthors.Items.Count == 0)
            {
                MessageBox.Show(this,
                    "Всі автори були видалені. Ви можете додати нових авторів.",
                    "Інформація",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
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

        private void cmbPublisher_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}