using System;
using System.Drawing;
using System.Windows.Forms;

namespace Laba_03
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControl1 = new TabControl();
            this.tabPage1 = new TabPage();
            this.label1 = new Label();
            this.txtApiKey = new TextBox();
            this.btnTestConnection = new Button();
            this.label2 = new Label();
            this.txtTarget = new TextBox();
            this.btnStartScan = new Button();
            this.label3 = new Label();
            this.txtScanId = new TextBox();
            this.btnGetStatus = new Button();
            this.btnGetResults = new Button();
            this.txtLog = new RichTextBox();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.SuspendLayout();
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Dock = DockStyle.Fill;
            this.tabControl1.Location = new Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new Size(800, 450);
            this.tabPage1.Controls.Add(this.txtLog);
            this.tabPage1.Controls.Add(this.btnGetResults);
            this.tabPage1.Controls.Add(this.btnGetStatus);
            this.tabPage1.Controls.Add(this.txtScanId);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.btnStartScan);
            this.tabPage1.Controls.Add(this.txtTarget);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.btnTestConnection);
            this.tabPage1.Controls.Add(this.txtApiKey);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Location = new Point(4, 24);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new Padding(3);
            this.tabPage1.Size = new Size(792, 422);
            this.tabPage1.Text = "Сканирование Nessus";
            this.label1.AutoSize = true;
            this.label1.Location = new Point(20, 20);
            this.label1.Name = "label1";
            this.label1.Size = new Size(49, 15);
            this.label1.Text = "API Key:";
            this.txtApiKey.Location = new Point(120, 17);
            this.txtApiKey.Name = "txtApiKey";
            this.txtApiKey.Size = new Size(300, 23);
            this.txtApiKey.PlaceholderText = "accessKey;secretKey";
            this.btnTestConnection.Location = new Point(450, 16);
            this.btnTestConnection.Name = "btnTestConnection";
            this.btnTestConnection.Size = new Size(120, 25);
            this.btnTestConnection.Text = "Тест подключения";
            this.btnTestConnection.Click += new EventHandler(this.btnTestConnection_Click);
            this.label2.AutoSize = true;
            this.label2.Location = new Point(20, 60);
            this.label2.Name = "label2";
            this.label2.Size = new Size(94, 15);
            this.label2.Text = "Цель (IP/хост):";
            this.txtTarget.Location = new Point(120, 57);
            this.txtTarget.Name = "txtTarget";
            this.txtTarget.Size = new Size(200, 23);
            this.txtTarget.Text = "192.168.1.1";
            this.btnStartScan.Location = new Point(350, 56);
            this.btnStartScan.Name = "btnStartScan";
            this.btnStartScan.Size = new Size(120, 25);
            this.btnStartScan.Text = "Запустить сканирование";
            this.btnStartScan.Click += new EventHandler(this.btnStartScan_Click);
            this.label3.AutoSize = true;
            this.label3.Location = new Point(20, 100);
            this.label3.Name = "label3";
            this.label3.Size = new Size(61, 15);
            this.label3.Text = "ID скана:";
            this.txtScanId.Location = new Point(120, 97);
            this.txtScanId.Name = "txtScanId";
            this.txtScanId.Size = new Size(150, 23);
            this.btnGetStatus.Location = new Point(290, 96);
            this.btnGetStatus.Name = "btnGetStatus";
            this.btnGetStatus.Size = new Size(100, 25);
            this.btnGetStatus.Text = "Статус";
            this.btnGetStatus.Click += new EventHandler(this.btnGetStatus_Click);
            this.btnGetResults.Location = new Point(400, 96);
            this.btnGetResults.Name = "btnGetResults";
            this.btnGetResults.Size = new Size(120, 25);
            this.btnGetResults.Text = "Получить результаты";
            this.btnGetResults.Click += new EventHandler(this.btnGetResults_Click);
            this.txtLog.Location = new Point(20, 140);
            this.txtLog.Name = "txtLog";
            this.txtLog.Size = new Size(750, 270);
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = RichTextBoxScrollBars.Vertical;
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(800, 450);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Nessus Лабa 3";
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.ResumeLayout(false);
        }

        private TabControl tabControl1;
        private TabPage tabPage1;
        private Label label1;
        private TextBox txtApiKey;
        private Button btnTestConnection;
        private Label label2;
        private TextBox txtTarget;
        private Button btnStartScan;
        private Label label3;
        private TextBox txtScanId;
        private Button btnGetStatus;
        private Button btnGetResults;
        private RichTextBox txtLog;
    }
}