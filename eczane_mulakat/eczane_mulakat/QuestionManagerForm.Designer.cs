namespace eczane_mulakat
{
    partial class QuestionManagerForm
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.grpActiveQuestions = new System.Windows.Forms.GroupBox();
            this.lstActiveQuestions = new System.Windows.Forms.ListBox();
            this.grpBackupQuestions = new System.Windows.Forms.GroupBox();
            this.lstBackupQuestions = new System.Windows.Forms.ListBox();
            this.grpQuestionDetails = new System.Windows.Forms.GroupBox();
            this.lblQuestionText = new System.Windows.Forms.Label();
            this.txtQuestionText = new System.Windows.Forms.TextBox();
            this.lblOptionA = new System.Windows.Forms.Label();
            this.txtOptionA = new System.Windows.Forms.TextBox();
            this.lblOptionB = new System.Windows.Forms.Label();
            this.txtOptionB = new System.Windows.Forms.TextBox();
            this.lblOptionC = new System.Windows.Forms.Label();
            this.txtOptionC = new System.Windows.Forms.TextBox();
            this.lblOptionD = new System.Windows.Forms.Label();
            this.txtOptionD = new System.Windows.Forms.TextBox();
            this.btnReplaceQuestion = new System.Windows.Forms.Button();
            this.btnAddQuestion = new System.Windows.Forms.Button();
            this.btnSaveChanges = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.grpActiveQuestions.SuspendLayout();
            this.grpBackupQuestions.SuspendLayout();
            this.grpQuestionDetails.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(312, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "🔧 Soru Yönetim Paneli";
            // 
            // grpActiveQuestions
            // 
            this.grpActiveQuestions.Controls.Add(this.lstActiveQuestions);
            this.grpActiveQuestions.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpActiveQuestions.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.grpActiveQuestions.Location = new System.Drawing.Point(25, 70);
            this.grpActiveQuestions.Name = "grpActiveQuestions";
            this.grpActiveQuestions.Size = new System.Drawing.Size(350, 300);
            this.grpActiveQuestions.TabIndex = 1;
            this.grpActiveQuestions.TabStop = false;
            this.grpActiveQuestions.Text = "📋 Aktif Sorular (20 Soru)";
            // 
            // lstActiveQuestions
            // 
            this.lstActiveQuestions.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lstActiveQuestions.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lstActiveQuestions.FormattingEnabled = true;
            this.lstActiveQuestions.ItemHeight = 15;
            this.lstActiveQuestions.Location = new System.Drawing.Point(15, 30);
            this.lstActiveQuestions.Name = "lstActiveQuestions";
            this.lstActiveQuestions.Size = new System.Drawing.Size(320, 259);
            this.lstActiveQuestions.TabIndex = 0;
            this.lstActiveQuestions.SelectedIndexChanged += new System.EventHandler(this.lstActiveQuestions_SelectedIndexChanged);
            // 
            // grpBackupQuestions
            // 
            this.grpBackupQuestions.Controls.Add(this.lstBackupQuestions);
            this.grpBackupQuestions.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpBackupQuestions.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(89)))), ((int)(((byte)(182)))));
            this.grpBackupQuestions.Location = new System.Drawing.Point(395, 70);
            this.grpBackupQuestions.Name = "grpBackupQuestions";
            this.grpBackupQuestions.Size = new System.Drawing.Size(350, 300);
            this.grpBackupQuestions.TabIndex = 2;
            this.grpBackupQuestions.TabStop = false;
            this.grpBackupQuestions.Text = "💾 Yedek Sorular (15 Soru)";
            // 
            // lstBackupQuestions
            // 
            this.lstBackupQuestions.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lstBackupQuestions.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lstBackupQuestions.FormattingEnabled = true;
            this.lstBackupQuestions.ItemHeight = 15;
            this.lstBackupQuestions.Location = new System.Drawing.Point(15, 30);
            this.lstBackupQuestions.Name = "lstBackupQuestions";
            this.lstBackupQuestions.Size = new System.Drawing.Size(320, 259);
            this.lstBackupQuestions.TabIndex = 0;
            this.lstBackupQuestions.SelectedIndexChanged += new System.EventHandler(this.lstBackupQuestions_SelectedIndexChanged);
            // 
            // grpQuestionDetails
            // 
            this.grpQuestionDetails.Controls.Add(this.lblQuestionText);
            this.grpQuestionDetails.Controls.Add(this.txtQuestionText);
            this.grpQuestionDetails.Controls.Add(this.lblOptionA);
            this.grpQuestionDetails.Controls.Add(this.txtOptionA);
            this.grpQuestionDetails.Controls.Add(this.lblOptionB);
            this.grpQuestionDetails.Controls.Add(this.txtOptionB);
            this.grpQuestionDetails.Controls.Add(this.lblOptionC);
            this.grpQuestionDetails.Controls.Add(this.txtOptionC);
            this.grpQuestionDetails.Controls.Add(this.lblOptionD);
            this.grpQuestionDetails.Controls.Add(this.txtOptionD);
            this.grpQuestionDetails.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpQuestionDetails.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.grpQuestionDetails.Location = new System.Drawing.Point(25, 390);
            this.grpQuestionDetails.Name = "grpQuestionDetails";
            this.grpQuestionDetails.Size = new System.Drawing.Size(720, 280);
            this.grpQuestionDetails.TabIndex = 3;
            this.grpQuestionDetails.TabStop = false;
            this.grpQuestionDetails.Text = "📝 Soru Detayları";
            // 
            // lblQuestionText
            // 
            this.lblQuestionText.AutoSize = true;
            this.lblQuestionText.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblQuestionText.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblQuestionText.Location = new System.Drawing.Point(15, 30);
            this.lblQuestionText.Name = "lblQuestionText";
            this.lblQuestionText.Size = new System.Drawing.Size(75, 15);
            this.lblQuestionText.TabIndex = 0;
            this.lblQuestionText.Text = "Soru Metni:";
            // 
            // txtQuestionText
            // 
            this.txtQuestionText.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtQuestionText.Location = new System.Drawing.Point(15, 50);
            this.txtQuestionText.Multiline = true;
            this.txtQuestionText.Name = "txtQuestionText";
            this.txtQuestionText.ReadOnly = true;
            this.txtQuestionText.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtQuestionText.Size = new System.Drawing.Size(690, 60);
            this.txtQuestionText.TabIndex = 1;
            // 
            // lblOptionA
            // 
            this.lblOptionA.AutoSize = true;
            this.lblOptionA.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblOptionA.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblOptionA.Location = new System.Drawing.Point(15, 125);
            this.lblOptionA.Name = "lblOptionA";
            this.lblOptionA.Size = new System.Drawing.Size(48, 15);
            this.lblOptionA.TabIndex = 2;
            this.lblOptionA.Text = "Şık A):";
            // 
            // txtOptionA
            // 
            this.txtOptionA.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtOptionA.Location = new System.Drawing.Point(15, 145);
            this.txtOptionA.Multiline = true;
            this.txtOptionA.Name = "txtOptionA";
            this.txtOptionA.ReadOnly = true;
            this.txtOptionA.Size = new System.Drawing.Size(330, 40);
            this.txtOptionA.TabIndex = 3;
            // 
            // lblOptionB
            // 
            this.lblOptionB.AutoSize = true;
            this.lblOptionB.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblOptionB.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblOptionB.Location = new System.Drawing.Point(375, 125);
            this.lblOptionB.Name = "lblOptionB";
            this.lblOptionB.Size = new System.Drawing.Size(48, 15);
            this.lblOptionB.TabIndex = 4;
            this.lblOptionB.Text = "Şık B):";
            // 
            // txtOptionB
            // 
            this.txtOptionB.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtOptionB.Location = new System.Drawing.Point(375, 145);
            this.txtOptionB.Multiline = true;
            this.txtOptionB.Name = "txtOptionB";
            this.txtOptionB.ReadOnly = true;
            this.txtOptionB.Size = new System.Drawing.Size(330, 40);
            this.txtOptionB.TabIndex = 5;
            // 
            // lblOptionC
            // 
            this.lblOptionC.AutoSize = true;
            this.lblOptionC.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblOptionC.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblOptionC.Location = new System.Drawing.Point(15, 200);
            this.lblOptionC.Name = "lblOptionC";
            this.lblOptionC.Size = new System.Drawing.Size(48, 15);
            this.lblOptionC.TabIndex = 6;
            this.lblOptionC.Text = "Şık C):";
            // 
            // txtOptionC
            // 
            this.txtOptionC.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtOptionC.Location = new System.Drawing.Point(15, 220);
            this.txtOptionC.Multiline = true;
            this.txtOptionC.Name = "txtOptionC";
            this.txtOptionC.ReadOnly = true;
            this.txtOptionC.Size = new System.Drawing.Size(330, 40);
            this.txtOptionC.TabIndex = 7;
            // 
            // lblOptionD
            // 
            this.lblOptionD.AutoSize = true;
            this.lblOptionD.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblOptionD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblOptionD.Location = new System.Drawing.Point(375, 200);
            this.lblOptionD.Name = "lblOptionD";
            this.lblOptionD.Size = new System.Drawing.Size(49, 15);
            this.lblOptionD.TabIndex = 8;
            this.lblOptionD.Text = "Şık D):";
            // 
            // txtOptionD
            // 
            this.txtOptionD.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtOptionD.Location = new System.Drawing.Point(375, 220);
            this.txtOptionD.Multiline = true;
            this.txtOptionD.Name = "txtOptionD";
            this.txtOptionD.ReadOnly = true;
            this.txtOptionD.Size = new System.Drawing.Size(330, 40);
            this.txtOptionD.TabIndex = 9;
            // 
            // btnReplaceQuestion
            // 
            this.btnReplaceQuestion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnReplaceQuestion.FlatAppearance.BorderSize = 0;
            this.btnReplaceQuestion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReplaceQuestion.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnReplaceQuestion.ForeColor = System.Drawing.Color.White;
            this.btnReplaceQuestion.Location = new System.Drawing.Point(770, 120);
            this.btnReplaceQuestion.Name = "btnReplaceQuestion";
            this.btnReplaceQuestion.Size = new System.Drawing.Size(150, 45);
            this.btnReplaceQuestion.TabIndex = 4;
            this.btnReplaceQuestion.Text = "🔄 Soru Değiştir";
            this.btnReplaceQuestion.UseVisualStyleBackColor = false;
            this.btnReplaceQuestion.Click += new System.EventHandler(this.btnReplaceQuestion_Click);
            // 
            // btnAddQuestion
            // 
            this.btnAddQuestion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnAddQuestion.FlatAppearance.BorderSize = 0;
            this.btnAddQuestion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddQuestion.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAddQuestion.ForeColor = System.Drawing.Color.White;
            this.btnAddQuestion.Location = new System.Drawing.Point(770, 180);
            this.btnAddQuestion.Name = "btnAddQuestion";
            this.btnAddQuestion.Size = new System.Drawing.Size(150, 45);
            this.btnAddQuestion.TabIndex = 5;
            this.btnAddQuestion.Text = "➕ Soru Ekle";
            this.btnAddQuestion.UseVisualStyleBackColor = false;
            this.btnAddQuestion.Click += new System.EventHandler(this.btnAddQuestion_Click);
            // 
            // btnSaveChanges
            // 
            this.btnSaveChanges.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnSaveChanges.FlatAppearance.BorderSize = 0;
            this.btnSaveChanges.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveChanges.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnSaveChanges.ForeColor = System.Drawing.Color.White;
            this.btnSaveChanges.Location = new System.Drawing.Point(770, 450);
            this.btnSaveChanges.Name = "btnSaveChanges";
            this.btnSaveChanges.Size = new System.Drawing.Size(150, 55);
            this.btnSaveChanges.TabIndex = 6;
            this.btnSaveChanges.Text = "💾 Değişiklikleri Kaydet";
            this.btnSaveChanges.UseVisualStyleBackColor = false;
            this.btnSaveChanges.Click += new System.EventHandler(this.btnSaveChanges_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(149)))), ((int)(((byte)(165)))), ((int)(((byte)(166)))));
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(770, 520);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(150, 45);
            this.btnClose.TabIndex = 7;
            this.btnClose.Text = "❌ Kapat";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // QuestionManagerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.ClientSize = new System.Drawing.Size(950, 700);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSaveChanges);
            this.Controls.Add(this.btnAddQuestion);
            this.Controls.Add(this.btnReplaceQuestion);
            this.Controls.Add(this.grpQuestionDetails);
            this.Controls.Add(this.grpBackupQuestions);
            this.Controls.Add(this.grpActiveQuestions);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "QuestionManagerForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Soru Yönetim Paneli - PharmaTest";
            this.grpActiveQuestions.ResumeLayout(false);
            this.grpBackupQuestions.ResumeLayout(false);
            this.grpQuestionDetails.ResumeLayout(false);
            this.grpQuestionDetails.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpActiveQuestions;
        private System.Windows.Forms.ListBox lstActiveQuestions;
        private System.Windows.Forms.GroupBox grpBackupQuestions;
        private System.Windows.Forms.ListBox lstBackupQuestions;
        private System.Windows.Forms.GroupBox grpQuestionDetails;
        private System.Windows.Forms.Label lblQuestionText;
        private System.Windows.Forms.TextBox txtQuestionText;
        private System.Windows.Forms.Label lblOptionA;
        private System.Windows.Forms.TextBox txtOptionA;
        private System.Windows.Forms.Label lblOptionB;
        private System.Windows.Forms.TextBox txtOptionB;
        private System.Windows.Forms.Label lblOptionC;
        private System.Windows.Forms.TextBox txtOptionC;
        private System.Windows.Forms.Label lblOptionD;
        private System.Windows.Forms.TextBox txtOptionD;
        private System.Windows.Forms.Button btnReplaceQuestion;
        private System.Windows.Forms.Button btnAddQuestion;
        private System.Windows.Forms.Button btnSaveChanges;
        private System.Windows.Forms.Button btnClose;
    }
}