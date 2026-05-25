using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Library
{
    partial class AuthorStatisticsForm
    {
        private IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AuthorStatisticsForm));
            this.lblHeader = new System.Windows.Forms.Label();
            this.checkedListBoxAuthors = new System.Windows.Forms.CheckedListBox();
            this.lblAuthors = new System.Windows.Forms.Label();
            this.btnShowStatistics = new System.Windows.Forms.Button();
            this.chartAuthorStatistics = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnBack = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.chartAuthorStatistics)).BeginInit();
            this.SuspendLayout();
            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Georgia", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.lblHeader.Location = new System.Drawing.Point(219, 20);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(321, 29);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "Статистика за авторами";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // checkedListBoxAuthors
            // 
            this.checkedListBoxAuthors.Font = new System.Drawing.Font("Georgia", 12F);
            this.checkedListBoxAuthors.FormattingEnabled = true;
            this.checkedListBoxAuthors.Location = new System.Drawing.Point(30, 110);
            this.checkedListBoxAuthors.Name = "checkedListBoxAuthors";
            this.checkedListBoxAuthors.Size = new System.Drawing.Size(300, 193);
            this.checkedListBoxAuthors.TabIndex = 1;
            // 
            // lblAuthors
            // 
            this.lblAuthors.AutoSize = true;
            this.lblAuthors.Font = new System.Drawing.Font("Georgia", 12F);
            this.lblAuthors.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.lblAuthors.Location = new System.Drawing.Point(30, 70);
            this.lblAuthors.Name = "lblAuthors";
            this.lblAuthors.Size = new System.Drawing.Size(127, 18);
            this.lblAuthors.TabIndex = 2;
            this.lblAuthors.Text = "Оберіть авторів:";
            // 
            // btnShowStatistics
            // 
            this.btnShowStatistics.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(185)))), ((int)(((byte)(182)))));
            this.btnShowStatistics.Font = new System.Drawing.Font("Georgia", 12F);
            this.btnShowStatistics.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.btnShowStatistics.Location = new System.Drawing.Point(30, 330);
            this.btnShowStatistics.Name = "btnShowStatistics";
            this.btnShowStatistics.Size = new System.Drawing.Size(300, 40);
            this.btnShowStatistics.TabIndex = 3;
            this.btnShowStatistics.Text = "Показати статистику";
            this.btnShowStatistics.UseVisualStyleBackColor = false;
            this.btnShowStatistics.Click += new System.EventHandler(this.btnShowStatistics_Click);
            // 
            // chartAuthorStatistics
            // 
            chartArea1.Name = "ChartArea1";
            this.chartAuthorStatistics.ChartAreas.Add(chartArea1);
            this.chartAuthorStatistics.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.chartAuthorStatistics.Location = new System.Drawing.Point(351, 70);
            this.chartAuthorStatistics.Name = "chartAuthorStatistics";
            this.chartAuthorStatistics.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.Chocolate;
            this.chartAuthorStatistics.Size = new System.Drawing.Size(400, 300);
            this.chartAuthorStatistics.TabIndex = 4;
            this.chartAuthorStatistics.Text = "chart1";
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.btnBack.Font = new System.Drawing.Font("Georgia", 12F);
            this.btnBack.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(185)))), ((int)(((byte)(182)))));
            this.btnBack.Location = new System.Drawing.Point(651, 402);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(100, 35);
            this.btnBack.TabIndex = 5;
            this.btnBack.Text = "Назад";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // AuthorStatisticsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(232)))), ((int)(((byte)(223)))));
            this.ClientSize = new System.Drawing.Size(784, 461);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.chartAuthorStatistics);
            this.Controls.Add(this.btnShowStatistics);
            this.Controls.Add(this.lblAuthors);
            this.Controls.Add(this.checkedListBoxAuthors);
            this.Controls.Add(this.lblHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "AuthorStatisticsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Статистика за авторами";
            this.Load += new System.EventHandler(this.AuthorStatisticsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chartAuthorStatistics)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label lblHeader;
        private CheckedListBox checkedListBoxAuthors;
        private Label lblAuthors;
        private Button btnShowStatistics;
        private Chart chartAuthorStatistics;
        private Button btnBack;
    }
}
