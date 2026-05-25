using System;
using System.Data;
using System.Windows.Forms;
using Library.ApiClients;

namespace Library
{
    public partial class ReaderRequestsForm : Form
    {
        private readonly LibrarianApiClient librarianApiClient = new LibrarianApiClient();

        public ReaderRequestsForm()
        {
            InitializeComponent();
        }

        private async void ReaderRequestsForm_Load(object sender, EventArgs e)
        {
            await LoadRequestsAsync();
        }

        private async System.Threading.Tasks.Task LoadRequestsAsync()
        {
            try
            {
                DataTable requestsTable = await librarianApiClient.GetActiveBookRequestsAsync();

                dgvRequests.DataSource = requestsTable;
                dgvRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvRequests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvRequests.MultiSelect = false;
                dgvRequests.ReadOnly = true;

                if (dgvRequests.Columns.Contains("Id"))
                    dgvRequests.Columns["Id"].Visible = false;

                if (dgvRequests.Columns.Contains("readerName"))
                    dgvRequests.Columns["readerName"].HeaderText = "ПІБ читача";

                if (dgvRequests.Columns.Contains("phone"))
                    dgvRequests.Columns["phone"].HeaderText = "Телефон";

                if (dgvRequests.Columns.Contains("address"))
                    dgvRequests.Columns["address"].HeaderText = "Адреса";

                if (dgvRequests.Columns.Contains("books"))
                    dgvRequests.Columns["books"].HeaderText = "Книги";

                if (dgvRequests.Columns.Contains("requestDate"))
                    dgvRequests.Columns["requestDate"].HeaderText = "Дата заявки";

                if (dgvRequests.Columns.Contains("status"))
                    dgvRequests.Columns["status"].HeaderText = "Статус";

                btnAddReader.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, 
                    $"Помилка при завантаженні заявок: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private int? GetSelectedRequestId()
        {
            if (dgvRequests.SelectedRows.Count == 0)
            {
                MessageBox.Show(this, 
                    "Будь ласка, оберіть заявку.",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return null;
            }

            DataGridViewRow row = dgvRequests.SelectedRows[0];

            if (row.Cells["Id"].Value == null)
            {
                MessageBox.Show(this, 
                    "Не вдалося визначити номер заявки.",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return null;
            }

            return Convert.ToInt32(row.Cells["Id"].Value);
        }

        private string GetSelectedPhone()
        {
            if (dgvRequests.SelectedRows.Count == 0)
            {
                MessageBox.Show(this, 
                    "Будь ласка, оберіть заявку.",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return null;
            }

            DataGridViewRow row = dgvRequests.SelectedRows[0];

            if (row.Cells["phone"].Value == null)
            {
                MessageBox.Show(this, 
                    "Не вдалося визначити телефон читача.",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return null;
            }

            return row.Cells["phone"].Value.ToString();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadRequestsAsync();
        }

        private async void btnCheckReader_Click(object sender, EventArgs e)
        {
            string phone = GetSelectedPhone();

            if (phone == null)
                return;

            try
            {
                var result = await librarianApiClient.CheckReaderByPhoneAsync(phone);

                MessageBox.Show(this, 
                    result.Message,
                    "Перевірка читача",
                    MessageBoxButtons.OK,
                    result.Exists ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

                btnAddReader.Enabled = !result.Exists;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, 
                    $"Помилка при перевірці читача: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnAddReader_Click(object sender, EventArgs e)
        {
            int? requestId = GetSelectedRequestId();

            if (requestId == null)
                return;

            try
            {
                await librarianApiClient.CreateReaderFromRequestAsync(requestId.Value);

                MessageBox.Show(this, 
                    "Читача успішно додано.",
                    "Успіх",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                btnAddReader.Enabled = false;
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

        private void btnGoToIssue_Click(object sender, EventArgs e)
        {
            FormNavigator.Open(this, new IssueReturnBooksForm());
        }

        private async void btnReject_Click(object sender, EventArgs e)
        {
            int? requestId = GetSelectedRequestId();

            if (requestId == null)
                return;

            DialogResult result = MessageBox.Show(this, 
                "Ви дійсно хочете відхилити цю заявку?",
                "Підтвердження",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                await librarianApiClient.UpdateBookRequestStatusAsync(requestId.Value, "Відхилена");

                MessageBox.Show(this, 
                    "Заявку відхилено.",
                    "Успіх",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                await LoadRequestsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, 
                    $"Помилка при відхиленні заявки: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnComplete_Click(object sender, EventArgs e)
        {
            int? requestId = GetSelectedRequestId();

            if (requestId == null)
                return;

            DialogResult result = MessageBox.Show(this, 
                "Позначити заявку як виконану?",
                "Підтвердження",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                await librarianApiClient.UpdateBookRequestStatusAsync(requestId.Value, "Виконана");

                MessageBox.Show(this, 
                    "Заявку позначено як виконану.",
                    "Успіх",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                await LoadRequestsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, 
                    $"Помилка при зміні статусу заявки: {ex.Message}",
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