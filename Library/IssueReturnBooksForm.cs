using System;
using System.Data;
using System.Windows.Forms;
using Library.ApiClients;

namespace Library
{
    public partial class IssueReturnBooksForm : Form
    {
        private readonly LibrarianApiClient librarianApiClient = new LibrarianApiClient();

        public IssueReturnBooksForm()
        {
            InitializeComponent();
        }

        private async void IssueReturnBooksForm_Load(object sender, EventArgs e)
        {
            await LoadReadersForIssueAsync();
            await LoadBooksForIssueAsync();
            await LoadReadersForReturnAsync();
        }

        private async System.Threading.Tasks.Task LoadReadersForIssueAsync()
        {
            try
            {
                DataTable readersTable = await librarianApiClient.GetReadersForIssueAsync();

                cmbReaderIssue.DataSource = readersTable;
                cmbReaderIssue.DisplayMember = "ReaderName";
                cmbReaderIssue.ValueMember = "IdReaderCard";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    $"Помилка при завантаженні читачів для видачі: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async System.Threading.Tasks.Task LoadBooksForIssueAsync()
        {
            try
            {
                DataTable booksTable = await librarianApiClient.GetBooksForIssueAsync();

                cmbBookIssue.DataSource = booksTable;
                cmbBookIssue.DisplayMember = "BookName";
                cmbBookIssue.ValueMember = "IdLibraryBook";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    $"Помилка при завантаженні книг для видачі: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async System.Threading.Tasks.Task LoadReadersForReturnAsync()
        {
            try
            {
                DataTable readersTable = await librarianApiClient.GetReadersForReturnAsync();

                cmbReaderReturn.DataSource = readersTable;
                cmbReaderReturn.DisplayMember = "ReaderName";
                cmbReaderReturn.ValueMember = "IdReaderCard";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    $"Помилка при завантаженні читачів для повернення: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void cmbReaderReturn_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbReaderReturn.SelectedValue == null)
                return;

            if (!int.TryParse(cmbReaderReturn.SelectedValue.ToString(), out int readerId))
                return;

            await LoadBooksForReturnAsync(readerId);
        }

        private async System.Threading.Tasks.Task LoadBooksForReturnAsync(int readerId)
        {
            try
            {
                DataTable booksTable = await librarianApiClient.GetBooksForReturnAsync(readerId);

                cmbBookReturn.DataSource = booksTable;
                cmbBookReturn.DisplayMember = "BookDisplay";
                cmbBookReturn.ValueMember = "IdInventory";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    $"Помилка при завантаженні книг для повернення: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnIssue_Click(object sender, EventArgs e)
        {
            if (cmbReaderIssue.SelectedValue == null || cmbBookIssue.SelectedValue == null)
            {
                MessageBox.Show(this, "Оберіть читача та книгу для видачі.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int readerId = Convert.ToInt32(cmbReaderIssue.SelectedValue);
            int libraryBookId = Convert.ToInt32(cmbBookIssue.SelectedValue);
            DateTime issueDate = dtpIssueDate.Value.Date;

            try
            {
                await librarianApiClient.IssueBookAsync(readerId, libraryBookId, issueDate);

                MessageBox.Show(this, "Книга успішно видана.", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadBooksForIssueAsync();
                await LoadReadersForReturnAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    $"Помилка при видачі книги: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnReturn_Click(object sender, EventArgs e)
        {
            if (cmbReaderReturn.SelectedValue == null || cmbBookReturn.SelectedValue == null)
            {
                MessageBox.Show(this, "Оберіть читача та книгу для повернення.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int readerId = Convert.ToInt32(cmbReaderReturn.SelectedValue);
            int inventoryId = Convert.ToInt32(cmbBookReturn.SelectedValue);
            DateTime returnDate = dtpReturnDate.Value.Date;

            try
            {
                await librarianApiClient.ReturnBookAsync(readerId, inventoryId, returnDate);

                MessageBox.Show(this, "Книга успішно повернена.", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadBooksForIssueAsync();
                await LoadReadersForReturnAsync();

                if (cmbReaderReturn.SelectedValue != null &&
                    int.TryParse(cmbReaderReturn.SelectedValue.ToString(), out int selectedReaderId))
                {
                    await LoadBooksForReturnAsync(selectedReaderId);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, 
                    $"Помилка при поверненні книги: {ex.Message}",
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