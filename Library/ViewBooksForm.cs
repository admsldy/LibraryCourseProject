using System;
using System.Data;
using System.Windows.Forms;
using Library.ApiClients;

namespace Library
{
    public partial class ViewBooksForm : Form
    {
        private readonly AdminApiClient adminApiClient = new AdminApiClient();

        public ViewBooksForm()
        {
            InitializeComponent();
        }

        private async void ViewBooksForm_Load(object sender, EventArgs e)
        {
            await LoadBooksAsync();
        }

        private async System.Threading.Tasks.Task LoadBooksAsync()
        {
            try
            {
                DataTable booksTable = await adminApiClient.GetBooksForViewAsync();

                dgvBooks.DataSource = booksTable;

                if (dgvBooks.Columns.Contains("ID"))
                    dgvBooks.Columns["ID"].Visible = false;

                if (dgvBooks.Columns.Contains("id"))
                    dgvBooks.Columns["id"].Visible = false;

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