using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace eczane_mulakat
{
    public partial class QuestionManagerForm : Form
    {
        private List<Question> _activeQuestions = new();
        private List<Question> _backupQuestions = new();
        private readonly string _csvPath;

        public QuestionManagerForm(string csvPath)
        {
            _csvPath = csvPath;
            InitializeComponent();
            LoadQuestions();
            SetupUI();
        }

        private void LoadQuestions()
        {
            try
            {
                // sorular.txt dosyasından hem aktif hem yedek soruları yükle
                LoadQuestionsFromTxt();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Sorular yüklenirken hata oluştu: {ex.Message}", "Hata", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadQuestionsFromTxt()
        {
            if (!File.Exists(_csvPath)) 
            {
                MessageBox.Show($"Sorular dosyası bulunamadı: {_csvPath}", "Hata", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var lines = File.ReadAllLines(_csvPath, Encoding.UTF8);
            _activeQuestions.Clear();
            _backupQuestions.Clear();

            bool inBackupSection = false;
            Question currentQuestion = null;
            int questionId = 1;

            foreach (var line in lines)
            {
                var trimmedLine = line.Trim();
                
                // Boş satırları ve başlık satırını atla
                if (string.IsNullOrEmpty(trimmedLine) || trimmedLine.StartsWith("(Eşleştirme:"))
                    continue;

                // Normal soru veya yedek soru kontrolü (– karakteri ile kontrol)
                if (trimmedLine.Contains("Soru ") && trimmedLine.Contains("–"))
                {
                    // Önceki soruyu kaydet
                    if (currentQuestion != null)
                    {
                        if (inBackupSection)
                            _backupQuestions.Add(currentQuestion);
                        else
                            _activeQuestions.Add(currentQuestion);
                    }

                    // Yedek soru bölümünü kontrol et
                    if (trimmedLine.StartsWith("Yedek Soru"))
                    {
                        inBackupSection = true;
                    }

                    currentQuestion = new Question
                    {
                        Id = questionId++,
                        Text = ""
                    };

                    // Soru başlığını ve metnini ayır
                    var parts = trimmedLine.Split('–');
                    if (parts.Length > 1)
                    {
                        currentQuestion.Text = parts[1].Trim();
                    }
                }
                else if (currentQuestion != null && !string.IsNullOrEmpty(trimmedLine))
                {
                    // Şıkları kontrol et
                    if (trimmedLine.StartsWith("A)"))
                    {
                        currentQuestion.OptionA = trimmedLine.Substring(2).Trim();
                    }
                    else if (trimmedLine.StartsWith("B)"))
                    {
                        currentQuestion.OptionB = trimmedLine.Substring(2).Trim();
                    }
                    else if (trimmedLine.StartsWith("C)"))
                    {
                        currentQuestion.OptionC = trimmedLine.Substring(2).Trim();
                    }
                    else if (trimmedLine.StartsWith("D)"))
                    {
                        currentQuestion.OptionD = trimmedLine.Substring(2).Trim();
                    }
                    else
                    {
                        // Soru metninin devamı
                        if (!string.IsNullOrEmpty(currentQuestion.Text))
                            currentQuestion.Text += " ";
                        currentQuestion.Text += trimmedLine;
                    }
                }
            }

            // Son soruyu ekle
            if (currentQuestion != null)
            {
                if (inBackupSection)
                    _backupQuestions.Add(currentQuestion);
                else
                    _activeQuestions.Add(currentQuestion);
            }
        }

        private void SetupUI()
        {
            RefreshActiveQuestionsList();
            RefreshBackupQuestionsList();
        }

        private void RefreshActiveQuestionsList()
        {
            lstActiveQuestions.Items.Clear();
            foreach (var question in _activeQuestions)
            {
                var shortText = question.Text.Length > 50 
                    ? question.Text.Substring(0, 50) + "..." 
                    : question.Text;
                lstActiveQuestions.Items.Add($"Soru {question.Id}: {shortText}");
            }
        }

        private void RefreshBackupQuestionsList()
        {
            lstBackupQuestions.Items.Clear();
            foreach (var question in _backupQuestions)
            {
                var shortText = question.Text.Length > 50 
                    ? question.Text.Substring(0, 50) + "..." 
                    : question.Text;
                lstBackupQuestions.Items.Add($"Yedek {question.Id}: {shortText}");
            }
        }

        private void btnReplaceQuestion_Click(object sender, EventArgs e)
        {
            if (lstActiveQuestions.SelectedIndex < 0 || lstBackupQuestions.SelectedIndex < 0)
            {
                MessageBox.Show("Lütfen değiştirilecek aktif soruyu ve yerine gelecek yedek soruyu seçin.", 
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var activeIndex = lstActiveQuestions.SelectedIndex;
            var backupIndex = lstBackupQuestions.SelectedIndex;

            var activeQuestion = _activeQuestions[activeIndex];
            var backupQuestion = _backupQuestions[backupIndex];

            var result = MessageBox.Show(
                $"'{activeQuestion.Text.Substring(0, Math.Min(50, activeQuestion.Text.Length))}...' sorusunu " +
                $"'{backupQuestion.Text.Substring(0, Math.Min(50, backupQuestion.Text.Length))}...' sorusuyla değiştirmek istediğinizden emin misiniz?",
                "Soru Değiştirme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // ID'yi koru, içeriği değiştir
                var originalId = activeQuestion.Id;
                backupQuestion.Id = originalId;
                _activeQuestions[activeIndex] = backupQuestion;

                RefreshActiveQuestionsList();
                ShowQuestionDetails(backupQuestion);
                
                MessageBox.Show("Soru başarıyla değiştirildi!", "Başarılı", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnAddQuestion_Click(object sender, EventArgs e)
        {
            if (lstBackupQuestions.SelectedIndex < 0)
            {
                MessageBox.Show("Lütfen eklenecek yedek soruyu seçin.", 
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var backupIndex = lstBackupQuestions.SelectedIndex;
            var backupQuestion = _backupQuestions[backupIndex];

            var result = MessageBox.Show(
                $"'{backupQuestion.Text.Substring(0, Math.Min(50, backupQuestion.Text.Length))}...' sorusunu " +
                "aktif sorulara eklemek istediğinizden emin misiniz?",
                "Soru Ekleme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Yeni ID ver
                var newId = _activeQuestions.Max(q => q.Id) + 1;
                var newQuestion = new Question
                {
                    Id = newId,
                    Text = backupQuestion.Text,
                    OptionA = backupQuestion.OptionA,
                    OptionB = backupQuestion.OptionB,
                    OptionC = backupQuestion.OptionC,
                    OptionD = backupQuestion.OptionD
                };

                _activeQuestions.Add(newQuestion);
                RefreshActiveQuestionsList();
                ShowQuestionDetails(newQuestion);
                
                MessageBox.Show("Soru başarıyla eklendi!", "Başarılı", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSaveChanges_Click(object sender, EventArgs e)
        {
            try
            {
                FileService.SaveQuestions(_activeQuestions, _csvPath);
                MessageBox.Show("Değişiklikler başarıyla kaydedildi!", "Başarılı", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kaydetme sırasında hata oluştu: {ex.Message}", "Hata", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lstActiveQuestions_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstActiveQuestions.SelectedIndex >= 0)
            {
                var question = _activeQuestions[lstActiveQuestions.SelectedIndex];
                ShowQuestionDetails(question);
            }
        }

        private void lstBackupQuestions_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstBackupQuestions.SelectedIndex >= 0)
            {
                var question = _backupQuestions[lstBackupQuestions.SelectedIndex];
                ShowQuestionDetails(question);
            }
        }

        private void ShowQuestionDetails(Question question)
        {
            txtQuestionText.Text = question.Text;
            txtOptionA.Text = question.OptionA;
            txtOptionB.Text = question.OptionB;
            txtOptionC.Text = question.OptionC;
            txtOptionD.Text = question.OptionD;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}