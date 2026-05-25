using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Library
{
    partial class BooksTakenStatisticsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BooksTakenStatisticsForm));
            this.lblHeader = new System.Windows.Forms.Label();
            this.checkedListBoxBooks = new System.Windows.Forms.CheckedListBox();
            this.btnShowStatistics = new System.Windows.Forms.Button();
            this.chartBookUsage = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lbBooks = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.chartBookUsage)).BeginInit();
            this.SuspendLayout();
            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Georgia", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.lblHeader.Location = new System.Drawing.Point(170, 20);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(416, 29);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "Статистика використання книг";
            // 
            // checkedListBoxBooks
            // 
            this.checkedListBoxBooks.Font = new System.Drawing.Font("Georgia", 12F);
            this.checkedListBoxBooks.FormattingEnabled = true;
            this.checkedListBoxBooks.Location = new System.Drawing.Point(30, 110);
            this.checkedListBoxBooks.Name = "checkedListBoxBooks";
            this.checkedListBoxBooks.Size = new System.Drawing.Size(300, 193);
            this.checkedListBoxBooks.TabIndex = 1;
            // 
            // btnShowStatistics
            // 
            this.btnShowStatistics.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(185)))), ((int)(((byte)(182)))));
            this.btnShowStatistics.Font = new System.Drawing.Font("Georgia", 12F);
            this.btnShowStatistics.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.btnShowStatistics.Location = new System.Drawing.Point(30, 330);
            this.btnShowStatistics.Name = "btnShowStatistics";
            this.btnShowStatistics.Size = new System.Drawing.Size(300, 40);
            this.btnShowStatistics.TabIndex = 2;
            this.btnShowStatistics.Text = "Показати статистику";
            this.btnShowStatistics.UseVisualStyleBackColor = false;
            this.btnShowStatistics.Click += new System.EventHandler(this.btnShowStatistics_Click);
            // 
            // chartBookUsage
            // 
            this.chartBookUsage.Location = new System.Drawing.Point(350, 70);
            this.chartBookUsage.Name = "chartBookUsage";
            this.chartBookUsage.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.Chocolate;
            this.chartBookUsage.Size = new System.Drawing.Size(400, 300);
            this.chartBookUsage.TabIndex = 3;
            this.chartBookUsage.Text = "chartBookUsage";
            // 
            // lbBooks
            // 
            this.lbBooks.AutoSize = true;
            this.lbBooks.Font = new System.Drawing.Font("Georgia", 12F);
            this.lbBooks.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.lbBooks.Location = new System.Drawing.Point(30, 70);
            this.lbBooks.Name = "lbBooks";
            this.lbBooks.Size = new System.Drawing.Size(117, 18);
            this.lbBooks.TabIndex = 5;
            this.lbBooks.Text = "Оберіть книги:";
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.btnBack.Font = new System.Drawing.Font("Georgia", 12F);
            this.btnBack.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(185)))), ((int)(((byte)(182)))));
            this.btnBack.Location = new System.Drawing.Point(650, 399);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(100, 40);
            this.btnBack.TabIndex = 4;
            this.btnBack.Text = "Назад";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // BooksTakenStatisticsForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(232)))), ((int)(((byte)(223)))));
            this.ClientSize = new System.Drawing.Size(784, 461);
            this.Controls.Add(this.lbBooks);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.chartBookUsage);
            this.Controls.Add(this.btnShowStatistics);
            this.Controls.Add(this.checkedListBoxBooks);
            this.Controls.Add(this.lblHeader);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "BooksTakenStatisticsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Статистика використання книг";
            this.Load += new System.EventHandler(this.BooksTakenStatisticsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chartBookUsage)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label lblHeader;
        private CheckedListBox checkedListBoxBooks;
        private Button btnShowStatistics;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartBookUsage;
        private Label lbBooks;
        private Button btnBack;
    }
}
