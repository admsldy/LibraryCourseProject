using System;
using System.Data;
using System.Windows.Forms;
using Library.ApiClients;
using Library.Dtos;

namespace Library
{
    public partial class ReaderCardForm : Form
    {
        private readonly LibrarianApiClient librarianApiClient = new LibrarianApiClient();

        public ReaderCardForm()
        {
            InitializeComponent();
            cmbReaders.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private async void ReaderCardForm_Load(object sender, EventArgs e)
        {
            await LoadReadersAsync();
        }

        private async System.Threading.Tasks.Task LoadReadersAsync()
        {
            try
            {
                DataTable readersTable = await librarianApiClient.GetReadersForSelectionAsync();

                cmbReaders.DataSource = readersTable;
                cmbReaders.DisplayMember = "ReaderName";
                cmbReaders.ValueMember = "IdReaderCard";
                cmbReaders.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, 
                    $"Помилка при завантаженні читачів: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void cmbReaders_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbReaders.SelectedValue == null)
                return;

            if (!int.TryParse(cmbReaders.SelectedValue.ToString(), out int readerId))
                return;

            await LoadReaderInfoAsync(readerId);
            await LoadReaderBooksAsync(readerId);
        }

        private async System.Threading.Tasks.Task LoadReaderInfoAsync(int readerId)
        {
            try
            {
                ReaderDto reader = await librarianApiClient.GetReaderCardInfoAsync(readerId);

                if (reader != null)
                {
                    txtAddress.Text = reader.Address ?? "Немає даних";
                    txtPhone.Text = reader.Phone ?? "Немає даних";
                }
                else
                {
                    txtAddress.Text = "Немає даних";
                    txtPhone.Text = "Немає даних";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, 
                    $"Помилка при завантаженні інформації про читача: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async System.Threading.Tasks.Task LoadReaderBooksAsync(int readerId)
        {
            try
            {
                DataTable booksTable = await librarianApiClient.GetReaderBooksAsync(readerId);

                dgvBooks.DataSource = booksTable;
                dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvBooks.MultiSelect = false;
                dgvBooks.ReadOnly = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, 
                    $"Помилка при завантаженні книг читача: {ex.Message}",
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