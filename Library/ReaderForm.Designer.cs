using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Library
{
    partial class ReaderForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReaderForm));
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnCatalog = new System.Windows.Forms.Button();
            this.btnBookAvailability = new System.Windows.Forms.Button();
            this.btnBookPopularity = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Georgia", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.lblTitle.Location = new System.Drawing.Point(265, 35);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(278, 29);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Вітаємо в бібліотеці!";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // btnCatalog
            // 
            this.btnCatalog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(185)))), ((int)(((byte)(182)))));
            this.btnCatalog.Font = new System.Drawing.Font("Georgia", 15.75F);
            this.btnCatalog.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.btnCatalog.Location = new System.Drawing.Point(280, 100);
            this.btnCatalog.Name = "btnCatalog";
            this.btnCatalog.Size = new System.Drawing.Size(240, 60);
            this.btnCatalog.TabIndex = 1;
            this.btnCatalog.Text = "Каталог";
            this.btnCatalog.UseVisualStyleBackColor = false;
            this.btnCatalog.Click += new System.EventHandler(this.btnCatalog_Click);
            // 
            // btnBookAvailability
            // 
            this.btnBookAvailability.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(185)))), ((int)(((byte)(182)))));
            this.btnBookAvailability.Font = new System.Drawing.Font("Georgia", 15.75F);
            this.btnBookAvailability.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.btnBookAvailability.Location = new System.Drawing.Point(280, 210);
            this.btnBookAvailability.Name = "btnBookAvailability";
            this.btnBookAvailability.Size = new System.Drawing.Size(240, 60);
            this.btnBookAvailability.TabIndex = 2;
            this.btnBookAvailability.Text = "Доступність книг";
            this.btnBookAvailability.UseVisualStyleBackColor = false;
            this.btnBookAvailability.Click += new System.EventHandler(this.btnBookAvailability_Click);
            // 
            // btnBookPopularity
            // 
            this.btnBookPopularity.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(185)))), ((int)(((byte)(182)))));
            this.btnBookPopularity.Font = new System.Drawing.Font("Georgia", 15.75F);
            this.btnBookPopularity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.btnBookPopularity.Location = new System.Drawing.Point(280, 320);
            this.btnBookPopularity.Name = "btnBookPopularity";
            this.btnBookPopularity.Size = new System.Drawing.Size(240, 60);
            this.btnBookPopularity.TabIndex = 3;
            this.btnBookPopularity.Text = "Популярність книг";
            this.btnBookPopularity.UseVisualStyleBackColor = false;
            this.btnBookPopularity.Click += new System.EventHandler(this.btnBookPopularity_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.btnExit.Font = new System.Drawing.Font("Georgia", 12F);
            this.btnExit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(185)))), ((int)(((byte)(182)))));
            this.btnExit.Location = new System.Drawing.Point(672, 414);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(100, 35);
            this.btnExit.TabIndex = 4;
            this.btnExit.Text = "Вийти";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // ReaderForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(232)))), ((int)(((byte)(223)))));
            this.ClientSize = new System.Drawing.Size(784, 461);
            this.Controls.Add(this.btnBookPopularity);
            this.Controls.Add(this.btnBookAvailability);
            this.Controls.Add(this.btnCatalog);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnExit);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "ReaderForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Панель Читача";
            this.Load += new System.EventHandler(this.ReaderForm_Load_1);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label lblTitle;
        private Button btnCatalog;
        private Button btnBookAvailability;
        private Button btnBookPopularity;
        private Button btnExit;
    }
}
