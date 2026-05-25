using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Library
{
    partial class StatisticsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StatisticsForm));
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnTopReaders = new System.Windows.Forms.Button();
            this.btnBookStatus = new System.Windows.Forms.Button();
            this.btnBooksTakenStatistics = new System.Windows.Forms.Button();
            this.btnAuthorStatistics = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Georgia", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.lblTitle.Location = new System.Drawing.Point(309, 22);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(159, 29);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Статистика";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // btnTopReaders
            // 
            this.btnTopReaders.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(185)))), ((int)(((byte)(182)))));
            this.btnTopReaders.Font = new System.Drawing.Font("Georgia", 15.75F);
            this.btnTopReaders.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.btnTopReaders.Location = new System.Drawing.Point(270, 80);
            this.btnTopReaders.Name = "btnTopReaders";
            this.btnTopReaders.Size = new System.Drawing.Size(240, 50);
            this.btnTopReaders.TabIndex = 1;
            this.btnTopReaders.Text = "Топ 3 Читачі";
            this.btnTopReaders.UseVisualStyleBackColor = false;
            this.btnTopReaders.Click += new System.EventHandler(this.btnTopReaders_Click);
            // 
            // btnBookStatus
            // 
            this.btnBookStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(185)))), ((int)(((byte)(182)))));
            this.btnBookStatus.Font = new System.Drawing.Font("Georgia", 15.75F);
            this.btnBookStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.btnBookStatus.Location = new System.Drawing.Point(270, 166);
            this.btnBookStatus.Name = "btnBookStatus";
            this.btnBookStatus.Size = new System.Drawing.Size(240, 50);
            this.btnBookStatus.TabIndex = 2;
            this.btnBookStatus.Text = "Статус приміриників";
            this.btnBookStatus.UseVisualStyleBackColor = false;
            this.btnBookStatus.Click += new System.EventHandler(this.btnBookStatus_Click);
            // 
            // btnBooksTakenStatistics
            // 
            this.btnBooksTakenStatistics.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(185)))), ((int)(((byte)(182)))));
            this.btnBooksTakenStatistics.Font = new System.Drawing.Font("Georgia", 15.75F);
            this.btnBooksTakenStatistics.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.btnBooksTakenStatistics.Location = new System.Drawing.Point(270, 247);
            this.btnBooksTakenStatistics.Name = "btnBooksTakenStatistics";
            this.btnBooksTakenStatistics.Size = new System.Drawing.Size(240, 50);
            this.btnBooksTakenStatistics.TabIndex = 3;
            this.btnBooksTakenStatistics.Text = "Використання книг";
            this.btnBooksTakenStatistics.UseVisualStyleBackColor = false;
            this.btnBooksTakenStatistics.Click += new System.EventHandler(this.btnBooksTakenStatistics_Click);
            // 
            // btnAuthorStatistics
            // 
            this.btnAuthorStatistics.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(185)))), ((int)(((byte)(182)))));
            this.btnAuthorStatistics.Font = new System.Drawing.Font("Georgia", 15.75F);
            this.btnAuthorStatistics.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.btnAuthorStatistics.Location = new System.Drawing.Point(270, 327);
            this.btnAuthorStatistics.Name = "btnAuthorStatistics";
            this.btnAuthorStatistics.Size = new System.Drawing.Size(240, 50);
            this.btnAuthorStatistics.TabIndex = 4;
            this.btnAuthorStatistics.Text = "Кількість книг авторів";
            this.btnAuthorStatistics.UseVisualStyleBackColor = false;
            this.btnAuthorStatistics.Click += new System.EventHandler(this.btnAuthorStatistics_Click);
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.btnBack.Font = new System.Drawing.Font("Georgia", 12F);
            this.btnBack.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(185)))), ((int)(((byte)(182)))));
            this.btnBack.Location = new System.Drawing.Point(672, 409);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(100, 40);
            this.btnBack.TabIndex = 5;
            this.btnBack.Text = "Назад";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // StatisticsForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(232)))), ((int)(((byte)(223)))));
            this.ClientSize = new System.Drawing.Size(784, 461);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnAuthorStatistics);
            this.Controls.Add(this.btnBooksTakenStatistics);
            this.Controls.Add(this.btnBookStatus);
            this.Controls.Add(this.btnTopReaders);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "StatisticsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Статистика";
            this.Load += new System.EventHandler(this.StatisticsForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label lblTitle;
        private Button btnTopReaders;
        private Button btnBookStatus;
        private Button btnBooksTakenStatistics;
        private Button btnAuthorStatistics;
        private Button btnBack;
    }
}
