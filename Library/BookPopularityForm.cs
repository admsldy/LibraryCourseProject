using System;
using System.Data;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Library.ApiClients;

namespace Library
{
    public partial class BookPopularityForm : Form
    {
        private readonly ReaderApiClient readerApiClient = new ReaderApiClient();

        public BookPopularityForm()
        {
            InitializeComponent();
        }

        private async System.Threading.Tasks.Task LoadBookPopularityAsync(DateTime? startDate, DateTime? endDate)
        {
            try
            {
                DataTable popularityTable = await readerApiClient.GetBookPopularityAsync(startDate, endDate);

                dgvBooks.DataSource = popularityTable;
                dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvBooks.MultiSelect = false;
                dgvBooks.ReadOnly = true;

                UpdateChart(popularityTable);
            }
            catch (Exception ex)
            {
                MessageBox.Show( this, 
                    $"Помилка при завантаженні статистики: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void UpdateChart(DataTable popularityTable)
        {
            chartBooks.Series.Clear();

            Series series = new Series
            {
                Name = "Кількість видач",
                ChartType = SeriesChartType.Column,
                XValueMember = "Назва книги",
                YValueMembers = "Кількість видач",
                IsVisibleInLegend = false
            };

            chartBooks.DataSource = popularityTable;
            chartBooks.Series.Add(series);

            if (chartBooks.ChartAreas.Count > 0)
            {
                chartBooks.ChartAreas[0].AxisX.LabelStyle.Angle = 0;
                chartBooks.ChartAreas[0].AxisX.LabelStyle.Interval = 1;
            }

            chartBooks.DataBind();
        }

        private async void btnShowStatistics_Click(object sender, EventArgs e)
        {
            DateTime? startDate = dtpStartDate.Checked ? dtpStartDate.Value.Date : (DateTime?)null;
            DateTime? endDate = dtpEndDate.Checked ? dtpEndDate.Value.Date : (DateTime?)null;

            if (startDate.HasValue && endDate.HasValue && startDate.Value > endDate.Value)
            {
                MessageBox.Show(this,
                    "Початкова дата не може бути пізніше кінцевої.",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            await LoadBookPopularityAsync(startDate, endDate);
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

        private void BookPopularityForm_Load(object sender, EventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
    }
}