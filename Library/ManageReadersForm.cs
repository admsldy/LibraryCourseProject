using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Library.ApiClients;

namespace Library
{
    public partial class ManageReadersForm : Form
    {
        private readonly LibrarianApiClient librarianApiClient = new LibrarianApiClient();
        private int selectedReaderId = 0;

        public ManageReadersForm()
        {
            InitializeComponent();
        }

        private async void ManageReadersForm_Load(object sender, EventArgs e)
        {
            await LoadReadersAsync();
        }

        private async System.Threading.Tasks.Task LoadReadersAsync()
        {
            try
            {
                DataTable readersTable = await librarianApiClient.GetAllReadersAsync();

                dgvReaders.DataSource = readersTable;
                dgvReaders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvReaders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvReaders.MultiSelect = false;
                dgvReaders.ReadOnly = true;

                if (dgvReaders.Columns.Contains("IdReaderCard"))
                    dgvReaders.Columns["IdReaderCard"].Visible = false;

                if (dgvReaders.Columns.Contains("idReaderCard"))
                    dgvReaders.Columns["idReaderCard"].Visible = false;

                if (dgvReaders.Columns.Contains("ID"))
                    dgvReaders.Columns["ID"].Visible = false;

                if (dgvReaders.Columns.Contains("id"))
                    dgvReaders.Columns["id"].Visible = false;

                if (dgvReaders.Columns.Contains("ReaderName"))
                    dgvReaders.Columns["ReaderName"].HeaderText = "ПІБ читача";

                if (dgvReaders.Columns.Contains("readerName"))
                    dgvReaders.Columns["readerName"].HeaderText = "ПІБ читача";

                if (dgvReaders.Columns.Contains("Ім'я Читача"))
                    dgvReaders.Columns["Ім'я Читача"].HeaderText = "ПІБ читача";

                if (dgvReaders.Columns.Contains("Address"))
                    dgvReaders.Columns["Address"].HeaderText = "Адреса";

                if (dgvReaders.Columns.Contains("address"))
                    dgvReaders.Columns["address"].HeaderText = "Адреса";

                if (dgvReaders.Columns.Contains("Phone"))
                    dgvReaders.Columns["Phone"].HeaderText = "Телефон";

                if (dgvReaders.Columns.Contains("phone"))
                    dgvReaders.Columns["phone"].HeaderText = "Телефон";

                ClearFields();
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

        private string FindColumnName(params string[] possibleNames)
        {
            foreach (string name in possibleNames)
            {
                if (dgvReaders.Columns.Contains(name))
                    return name;
            }

            return null;
        }

        private void ClearFields()
        {
            selectedReaderId = 0;
            txtReaderName.Clear();
            txtAddress.Clear();
            txtPhone.Clear();
        }

        private bool ValidateReaderInput(string readerName, string address, string phone)
        {
            if (string.IsNullOrWhiteSpace(readerName))
            {
                MessageBox.Show(this, "Введіть ПІБ читача.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!Regex.IsMatch(readerName, @"^[a-zA-Zа-яА-ЯіІїЇєЄґҐ\s]+$"))
            {
                MessageBox.Show(this, "ПІБ може містити тільки літери та пробіли.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(address))
            {
                MessageBox.Show(this, "Введіть адресу.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(phone))
            {
                MessageBox.Show(this, "Введіть телефон.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!Regex.IsMatch(phone, @"^\d{9}$"))
            {
                MessageBox.Show(this, "Телефон повинен містити 9 цифр після +380.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void dgvReaders_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvReaders.SelectedRows.Count == 0)
                return;

            string idColumn = FindColumnName("IdReaderCard", "idReaderCard", "ID", "id");
            string nameColumn = FindColumnName("ReaderName", "readerName", "Ім'я Читача", "Ім’я Читача", "ПІБ читача");
            string addressColumn = FindColumnName("Address", "address", "Адреса");
            string phoneColumn = FindColumnName("Phone", "phone", "Телефон");

            if (idColumn == null || nameColumn == null || addressColumn == null || phoneColumn == null)
                return;

            DataGridViewRow row = dgvReaders.SelectedRows[0];

            selectedReaderId = Convert.ToInt32(row.Cells[idColumn].Value);
            txtReaderName.Text = row.Cells[nameColumn].Value?.ToString();
            txtAddress.Text = row.Cells[addressColumn].Value?.ToString();
            txtPhone.Text = row.Cells[phoneColumn].Value?.ToString();
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            string readerName = txtReaderName.Text.Trim();
            string address = txtAddress.Text.Trim();
            string phone = txtPhone.Text.Trim();

            if (!ValidateReaderInput(readerName, address, phone))
                return;

            try
            {
                await librarianApiClient.AddReaderAsync(readerName, address, phone);

                MessageBox.Show(this, "Читача успішно додано.", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadReadersAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    $"Помилка при додаванні читача: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnEdit_Click(object sender, EventArgs e)
        {
            if (selectedReaderId == 0)
            {
                MessageBox.Show(this, "Оберіть читача для редагування.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string readerName = txtReaderName.Text.Trim();
            string address = txtAddress.Text.Trim();
            string phone = txtPhone.Text.Trim();

            if (!ValidateReaderInput(readerName, address, phone))
                return;

            try
            {
                await librarianApiClient.UpdateReaderAsync(selectedReaderId, readerName, address, phone);

                MessageBox.Show(this, "Дані читача успішно оновлено.", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadReadersAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    $"Помилка при редагуванні читача: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedReaderId == 0)
            {
                MessageBox.Show(this, "Оберіть читача для видалення.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Ви дійсно хочете видалити цього читача?",
                "Підтвердження",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                await librarianApiClient.DeleteReaderAsync(selectedReaderId);

                MessageBox.Show(this, "Читача успішно видалено.", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadReadersAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,   
                    $"Помилка при видаленні читача: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Owner?.Show();
            this.Hide();
        }

        private void dgvReaders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            dgvReaders_SelectionChanged(sender, e);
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