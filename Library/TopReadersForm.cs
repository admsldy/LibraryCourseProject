using System;
using System.Data;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Library.ApiClients;

namespace Library
{
    public partial class TopReadersForm : Form
    {
        private readonly LibrarianApiClient librarianApiClient = new LibrarianApiClient();

        public TopReadersForm()
        {
            InitializeComponent();
        }

        private async void TopReadersForm_Load(object sender, EventArgs e)
        {
            await LoadTopReadersChartAsync();
        }

        private async System.Threading.Tasks.Task LoadTopReadersChartAsync()
        {
            try
            {
                DataTable data = await librarianApiClient.GetTopReadersAsync();

                chartTopReaders.Series.Clear();
                var series = chartTopReaders.Series.Add("Читачі");
                series.ChartType = SeriesChartType.Column;

                foreach (DataRow row in data.Rows)
                {
                    series.Points.AddXY(row["Читач"], row["Кількість книг"]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, 
                    $"Помилка при завантаженні топ читачів: {ex.Message}",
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