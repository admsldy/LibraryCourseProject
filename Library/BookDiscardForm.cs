using System;
using System.Data;
using System.Windows.Forms;
using Library.ApiClients;

namespace Library
{
    public partial class BookDiscardForm : Form
    {
        private readonly LibrarianApiClient librarianApiClient = new LibrarianApiClient();

        public BookDiscardForm()
        {
            InitializeComponent();
            cmbBooks.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private async void BookDiscardForm_Load(object sender, EventArgs e)
        {
            await LoadBooksAsync();
        }

        private async System.Threading.Tasks.Task LoadBooksAsync()
        {
            try
            {
                DataTable booksTable = await librarianApiClient.GetBooksForDiscardAsync();

                cmbBooks.DataSource = booksTable;
                cmbBooks.DisplayMember = "BookName";
                cmbBooks.ValueMember = "IdLibraryBook";
                cmbBooks.SelectedIndex = -1;

                dgvCopies.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvCopies.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvCopies.MultiSelect = false;
                dgvCopies.ReadOnly = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show( this, 
                    $"Помилка при завантаженні списку книг: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async System.Threading.Tasks.Task LoadBookCopiesAsync(int bookId)
        {
            try
            {
                DataTable copiesTable = await librarianApiClient.GetBookCopiesForDiscardAsync(bookId);

                dgvCopies.DataSource = copiesTable;
                dgvCopies.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvCopies.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvCopies.MultiSelect = false;
                dgvCopies.ReadOnly = true;

                if (dgvCopies.Columns.Contains("Інвентарний номер"))
                    dgvCopies.Columns["Інвентарний номер"].Visible = false;

                if (dgvCopies.Columns.Contains("IdInventory"))
                    dgvCopies.Columns["IdInventory"].Visible = false;

                if (dgvCopies.Columns.Contains("idInventory"))
                    dgvCopies.Columns["idInventory"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, 
                    $"Помилка при завантаженні примірників: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void cmbBooks_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbBooks.SelectedValue == null)
                return;

            if (!int.TryParse(cmbBooks.SelectedValue.ToString(), out int bookId))
                return;

            await LoadBookCopiesAsync(bookId);
        }

        private string GetInventoryColumnName()
        {
            if (dgvCopies.Columns.Contains("Інвентарний номер"))
                return "Інвентарний номер";

            if (dgvCopies.Columns.Contains("IdInventory"))
                return "IdInventory";

            if (dgvCopies.Columns.Contains("idInventory"))
                return "idInventory";

            return null;
        }

        private async void btnDiscard_Click(object sender, EventArgs e)
        {
            if (dgvCopies.SelectedRows.Count == 0)
            {
                MessageBox.Show(this, 
                    "Будь ласка, оберіть примірник для списання.",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string inventoryColumn = GetInventoryColumnName();

            if (inventoryColumn == null)
            {
                MessageBox.Show(this,
                    "Не вдалося визначити інвентарний номер примірника.",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            int inventoryId = Convert.ToInt32(dgvCopies.SelectedRows[0].Cells[inventoryColumn].Value);

            DialogResult result = MessageBox.Show(this, 
                "Ви дійсно хочете списати цей примірник?",
                "Підтвердження",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                await librarianApiClient.DiscardBookCopyAsync(inventoryId);

                MessageBox.Show(this,
                    "Примірник успішно списано.",
                    "Успіх",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                if (cmbBooks.SelectedValue != null &&
                    int.TryParse(cmbBooks.SelectedValue.ToString(), out int selectedBookId))
                {
                    await LoadBookCopiesAsync(selectedBookId);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    $"Помилка при списанні примірника: {ex.Message}",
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