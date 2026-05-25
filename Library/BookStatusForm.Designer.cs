using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Library
{
    partial class BookStatusForm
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
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BookStatusForm));
            this.cmbBooks = new System.Windows.Forms.ComboBox();
            this.chartBookStatus = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblBookName = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.chartBookStatus)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbBooks
            // 
            this.cmbBooks.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBooks.Font = new System.Drawing.Font("Georgia", 12F);
            this.cmbBooks.FormattingEnabled = true;
            this.cmbBooks.Location = new System.Drawing.Point(265, 12);
            this.cmbBooks.Name = "cmbBooks";
            this.cmbBooks.Size = new System.Drawing.Size(360, 26);
            this.cmbBooks.TabIndex = 1;
            this.cmbBooks.SelectedIndexChanged += new System.EventHandler(this.cmbBooks_SelectedIndexChanged);
            // 
            // chartBookStatus
            // 
            this.chartBookStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(232)))), ((int)(((byte)(223)))));
            this.chartBookStatus.BorderlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(185)))), ((int)(((byte)(182)))));
            chartArea1.Name = "ChartArea1";
            this.chartBookStatus.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartBookStatus.Legends.Add(legend1);
            this.chartBookStatus.Location = new System.Drawing.Point(49, 57);
            this.chartBookStatus.Name = "chartBookStatus";
            this.chartBookStatus.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.Chocolate;
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Статус";
            this.chartBookStatus.Series.Add(series1);
            this.chartBookStatus.Size = new System.Drawing.Size(700, 385);
            this.chartBookStatus.TabIndex = 2;
            this.chartBookStatus.Text = "chartBookStatus";
            title1.Font = new System.Drawing.Font("Georgia", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            title1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            title1.Name = "BookStatusTitle";
            title1.Text = "Статус примірників книги";
            this.chartBookStatus.Titles.Add(title1);
            // 
            // lblBookName
            // 
            this.lblBookName.AutoSize = true;
            this.lblBookName.Font = new System.Drawing.Font("Georgia", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblBookName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.lblBookName.Location = new System.Drawing.Point(123, 13);
            this.lblBookName.Name = "lblBookName";
            this.lblBookName.Size = new System.Drawing.Size(140, 23);
            this.lblBookName.TabIndex = 4;
            this.lblBookName.Text = "Оберіть книгу:";
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.btnBack.Font = new System.Drawing.Font("Georgia", 12F);
            this.btnBack.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(185)))), ((int)(((byte)(182)))));
            this.btnBack.Location = new System.Drawing.Point(688, 448);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(100, 40);
            this.btnBack.TabIndex = 3;
            this.btnBack.Text = "Назад";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // BookStatusForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(232)))), ((int)(((byte)(223)))));
            this.ClientSize = new System.Drawing.Size(800, 500);
            this.Controls.Add(this.lblBookName);
            this.Controls.Add(this.cmbBooks);
            this.Controls.Add(this.chartBookStatus);
            this.Controls.Add(this.btnBack);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "BookStatusForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Статус примірників книг";
            this.Load += new System.EventHandler(this.BookStatusForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chartBookStatus)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private ComboBox cmbBooks;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartBookStatus;
        private Label lblBookName;
        private Button btnBack;
    }
}
