namespace eczane_mulakat
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblProgress;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label lblQuestion;
        private System.Windows.Forms.RadioButton rbA;
        private System.Windows.Forms.RadioButton rbB;
        private System.Windows.Forms.RadioButton rbC;
        private System.Windows.Forms.RadioButton rbD;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Button btnReport;
        private System.Windows.Forms.Panel pnlStart;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Button btnAdmin;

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
            this.lblProgress = new System.Windows.Forms.Label();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.lblQuestion = new System.Windows.Forms.Label();
            this.rbA = new System.Windows.Forms.RadioButton();
            this.rbB = new System.Windows.Forms.RadioButton();
            this.rbC = new System.Windows.Forms.RadioButton();
            this.rbD = new System.Windows.Forms.RadioButton();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnReport = new System.Windows.Forms.Button();
            this.pnlStart = new System.Windows.Forms.Panel();
            this.pnlCard = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnAdmin = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(820, 520);
            this.Text = "Eczane Mülakat Sistemi";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.FromArgb(236, 240, 241);
            
            // pnlStart - Ana container (gradient arka plan efekti için)
            this.pnlStart.Location = new System.Drawing.Point(0, 0);
            this.pnlStart.Size = new System.Drawing.Size(820, 520);
            this.pnlStart.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.pnlStart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlStart.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlStart_Paint);
            
            // pnlCard - Merkezi kart (gölge efekti ile)
            this.pnlCard.Location = new System.Drawing.Point(260, 100);
            this.pnlCard.Size = new System.Drawing.Size(300, 320);
            this.pnlCard.BackColor = System.Drawing.Color.White;
            this.pnlCard.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.pnlCard.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlCard_Paint);
            
            // lblTitle - Ana başlık
            this.lblTitle.Text = "💊 PharmaTest";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(41, 128, 185);
            this.lblTitle.Location = new System.Drawing.Point(20, 25);
            this.lblTitle.Size = new System.Drawing.Size(260, 40);
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            
            // lblSubtitle - Alt başlık
            this.lblSubtitle.Text = "Eczacı Değerlendirme Sistemi";
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(127, 140, 141);
            this.lblSubtitle.Location = new System.Drawing.Point(20, 65);
            this.lblSubtitle.Size = new System.Drawing.Size(260, 20);
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            
            // lblWelcome - Hoş geldin mesajı
            this.lblWelcome.Text = "Teste başlamak için lütfen\nad ve soyadınızı girin";
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.lblWelcome.Location = new System.Drawing.Point(20, 105);
            this.lblWelcome.Size = new System.Drawing.Size(260, 35);
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            
            // txtFullName - Ad soyad girişi (modern stil)
            this.txtFullName.PlaceholderText = "Ad Soyad";
            this.txtFullName.Location = new System.Drawing.Point(30, 160);
            this.txtFullName.Size = new System.Drawing.Size(240, 30);
            this.txtFullName.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtFullName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFullName.BackColor = System.Drawing.Color.FromArgb(248, 249, 250);
            this.txtFullName.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.txtFullName.Multiline = true;
            this.txtFullName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtFullName.Paint += new System.Windows.Forms.PaintEventHandler(this.txtFullName_Paint);
            this.txtFullName.Enter += new System.EventHandler(this.txtFullName_Enter);
            this.txtFullName.Leave += new System.EventHandler(this.txtFullName_Leave);
            
            // btnStart - Başla butonu (modern stil)
            this.btnStart.Text = "🚀 Teste Başla";
            this.btnStart.Location = new System.Drawing.Point(30, 220);
            this.btnStart.Size = new System.Drawing.Size(240, 45);
            this.btnStart.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnStart.BackColor = System.Drawing.Color.FromArgb(46, 204, 113);
            this.btnStart.ForeColor = System.Drawing.Color.White;
            this.btnStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStart.FlatAppearance.BorderSize = 0;
            this.btnStart.UseVisualStyleBackColor = false;
            this.btnStart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            this.btnStart.Paint += new System.Windows.Forms.PaintEventHandler(this.btnStart_Paint);
            this.btnStart.MouseEnter += new System.EventHandler(this.btnStart_MouseEnter);
            this.btnStart.MouseLeave += new System.EventHandler(this.btnStart_MouseLeave);

            // btnAdmin - Admin paneli butonu (sağ üst köşe)
            this.btnAdmin.Text = "🔧";
            this.btnAdmin.Location = new System.Drawing.Point(770, 10);
            this.btnAdmin.Size = new System.Drawing.Size(40, 30);
            this.btnAdmin.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnAdmin.BackColor = System.Drawing.Color.FromArgb(155, 89, 182);
            this.btnAdmin.ForeColor = System.Drawing.Color.White;
            this.btnAdmin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdmin.FlatAppearance.BorderSize = 0;
            this.btnAdmin.UseVisualStyleBackColor = false;
            this.btnAdmin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdmin.Visible = false;
            this.btnAdmin.Click += new System.EventHandler(this.btnAdmin_Click);

            // lblProgress
            this.lblProgress.AutoSize = true;
            this.lblProgress.Location = new System.Drawing.Point(12, 9);
            this.lblProgress.Name = "lblProgress";
            this.lblProgress.Size = new System.Drawing.Size(44, 16);
            this.lblProgress.TabIndex = 0;
            this.lblProgress.Text = "Soru: ";

            // progressBar
            this.progressBar.Location = new System.Drawing.Point(12, 28);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(796, 23);
            this.progressBar.TabIndex = 1;

            // lblQuestion
            this.lblQuestion.Location = new System.Drawing.Point(12, 70);
            this.lblQuestion.Name = "lblQuestion";
            this.lblQuestion.Size = new System.Drawing.Size(796, 100);
            this.lblQuestion.TabIndex = 2;
            this.lblQuestion.Text = "Soru metni burada görünecek";

            // rbA
            this.rbA.AutoSize = true;
            this.rbA.Location = new System.Drawing.Point(12, 190);
            this.rbA.Name = "rbA";
            this.rbA.Size = new System.Drawing.Size(39, 20);
            this.rbA.TabIndex = 3;
            this.rbA.TabStop = true;
            this.rbA.Text = "A)";
            this.rbA.UseVisualStyleBackColor = true;

            // rbB
            this.rbB.AutoSize = true;
            this.rbB.Location = new System.Drawing.Point(12, 220);
            this.rbB.Name = "rbB";
            this.rbB.Size = new System.Drawing.Size(39, 20);
            this.rbB.TabIndex = 4;
            this.rbB.TabStop = true;
            this.rbB.Text = "B)";
            this.rbB.UseVisualStyleBackColor = true;

            // rbC
            this.rbC.AutoSize = true;
            this.rbC.Location = new System.Drawing.Point(12, 250);
            this.rbC.Name = "rbC";
            this.rbC.Size = new System.Drawing.Size(39, 20);
            this.rbC.TabIndex = 5;
            this.rbC.TabStop = true;
            this.rbC.Text = "C)";
            this.rbC.UseVisualStyleBackColor = true;

            // rbD
            this.rbD.AutoSize = true;
            this.rbD.Location = new System.Drawing.Point(12, 280);
            this.rbD.Name = "rbD";
            this.rbD.Size = new System.Drawing.Size(40, 20);
            this.rbD.TabIndex = 6;
            this.rbD.TabStop = true;
            this.rbD.Text = "D)";
            this.rbD.UseVisualStyleBackColor = true;

            // btnBack
            this.btnBack.Location = new System.Drawing.Point(12, 450);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(100, 30);
            this.btnBack.TabIndex = 7;
            this.btnBack.Text = "Geri";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);

            // btnNext
            this.btnNext.Location = new System.Drawing.Point(708, 450);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(100, 30);
            this.btnNext.TabIndex = 8;
            this.btnNext.Text = "İleri";
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);

            // btnReport
            this.btnReport.Location = new System.Drawing.Point(360, 450);
            this.btnReport.Name = "btnReport";
            this.btnReport.Size = new System.Drawing.Size(100, 30);
            this.btnReport.TabIndex = 9;
            this.btnReport.Text = "Rapor";
            this.btnReport.UseVisualStyleBackColor = true;
            this.btnReport.Click += new System.EventHandler(this.btnReport_Click);

            // Kontrol hiyerarşisi
            this.pnlCard.Controls.Add(this.lblTitle);
            this.pnlCard.Controls.Add(this.lblSubtitle);
            this.pnlCard.Controls.Add(this.lblWelcome);
            this.pnlCard.Controls.Add(this.txtFullName);
            this.pnlCard.Controls.Add(this.btnStart);
            
            this.pnlStart.Controls.Add(this.pnlCard);

            // Ana form kontrolleri
            this.Controls.Add(this.pnlStart);
            this.Controls.Add(this.lblProgress);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.lblQuestion);
            this.Controls.Add(this.rbA);
            this.Controls.Add(this.rbB);
            this.Controls.Add(this.rbC);
            this.Controls.Add(this.rbD);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.btnReport);
            this.Controls.Add(this.btnAdmin);
            
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

