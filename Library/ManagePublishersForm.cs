using System;
using System.Data;
using System.Windows.Forms;
using Library.ApiClients;

namespace Library
{
    public partial class ManagePublishersForm : Form
    {
        private readonly AdminApiClient adminApiClient = new AdminApiClient();
        private string selectedPublisherName = "";

        public ManagePublishersForm()
        {
            InitializeComponent();
        }

        private async void ManagePublishersForm_Load(object sender, EventArgs e)
        {
            await LoadPublishersAsync();
        }

        private async System.Threading.Tasks.Task LoadPublishersAsync()
        {
            try
            {
                DataTable publishersTable = await adminApiClient.GetPublishersAsync();

                dgvPublishers.DataSource = publishersTable;
                dgvPublishers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvPublishers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvPublishers.MultiSelect = false;
                dgvPublishers.ReadOnly = true;

                if (dgvPublishers.Columns.Contains("namePublisher"))
                    dgvPublishers.Columns["namePublisher"].HeaderText = "Видавництво";

                if (dgvPublishers.Columns.Contains("NamePublisher"))
                    dgvPublishers.Columns["NamePublisher"].HeaderText = "Видавництво";

                txtPublisherName.Clear();
                selectedPublisherName = "";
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

        private string GetPublisherColumnName()
        {
            if (dgvPublishers.Columns.Contains("NamePublisher"))
                return "NamePublisher";

            if (dgvPublishers.Columns.Contains("namePublisher"))
                return "namePublisher";

            return null;
        }

        private void dgvPublishers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPublishers.SelectedRows.Count == 0)
                return;

            string columnName = GetPublisherColumnName();

            if (columnName == null)
                return;

            object value = dgvPublishers.SelectedRows[0].Cells[columnName].Value;

            if (value == null)
                return;

            selectedPublisherName = value.ToString();
            txtPublisherName.Text = selectedPublisherName;
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            string publisherName = txtPublisherName.Text.Trim();

            if (string.IsNullOrWhiteSpace(publisherName))
            {
                MessageBox.Show(this, "Введіть назву видавництва.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                await adminApiClient.AddPublisherAsync(publisherName);

                MessageBox.Show(this, "Видавництво успішно додано.", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadPublishersAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    $"Помилка при додаванні видавництва: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnEdit_Click(object sender, EventArgs e)
        {
            string newPublisherName = txtPublisherName.Text.Trim();

            if (string.IsNullOrWhiteSpace(selectedPublisherName))
            {
                MessageBox.Show(this, "Оберіть видавництво для редагування.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(newPublisherName))
            {
                MessageBox.Show(this, "Введіть нову назву видавництва.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                await adminApiClient.UpdatePublisherAsync(selectedPublisherName, newPublisherName);

                MessageBox.Show(this, "Видавництво успішно оновлено.", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadPublishersAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    $"Помилка при редагуванні видавництва: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(selectedPublisherName))
            {
                MessageBox.Show(this, "Оберіть видавництво для видалення.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(this, 
                $"Ви дійсно хочете видалити видавництво \"{selectedPublisherName}\"?",
                "Підтвердження",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                await adminApiClient.DeletePublisherAsync(selectedPublisherName);

                MessageBox.Show(this, "Видавництво успішно видалено.", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadPublishersAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    $"Помилка при видаленні видавництва: {ex.Message}",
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