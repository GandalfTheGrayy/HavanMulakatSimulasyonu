using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace eczane_mulakat
{
    public partial class Form1 : Form
    {
        private List<Question> _questions = new();
        private SessionState _state = new();
        private string _questionsPath;
        private string _logPath = Path.Combine(AppContext.BaseDirectory, "oturum.csv");

        public Form1()
        {
            InitializeComponent();
            
            // sorular.txt dosyasını otomatik bul
            _questionsPath = ResolveQuestionsPath();
            
            this.Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_questionsPath) || !File.Exists(_questionsPath))
            {
                MessageBox.Show($"sorular.txt bulunamadı.\nAranan konum: {Application.StartupPath} ve üst dizinleri.\nLütfen dosyayı 'eczane mülakat' ana klasörüne yerleştirin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
                return;
            }
            try
            {
                _questions = FileService.LoadQuestions(_questionsPath);
                if (_questions.Count == 0)
                {
                    MessageBox.Show("Geçerli soru bulunamadı (sorular.txt formatını kontrol edin).", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Application.Exit();
                    return;
                }
                if (_questions.Count < 20)
                {
                    MessageBox.Show("20'den az soru bulundu; ilk bulunanlar ile devam edilecek.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (FileNotFoundException ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sorular yüklenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
                return;
            }
        
            // Başlangıç (modern onboarding paneli): yalnızca ad-soyad paneli görünür
            pnlStart.Visible = true;
            this.AcceptButton = btnStart;
            lblQuestion.Visible = false;
            rbA.Visible = rbB.Visible = rbC.Visible = rbD.Visible = false;
            btnBack.Visible = false;
            btnNext.Visible = false;
            btnReport.Visible = false;
            progressBar.Visible = false;
            lblProgress.Visible = false;
            txtFullName.Focus();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            var name = (txtFullName.Text ?? "").Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Lütfen ad soyad girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return;
            }
        
            _state.FullName = name;
        
            // Quiz görünümü
            pnlStart.Visible = false;
            lblQuestion.Visible = true;
            rbA.Visible = rbB.Visible = rbC.Visible = rbD.Visible = true;
            btnBack.Visible = true;
            btnNext.Visible = true;
            btnReport.Visible = false;
            progressBar.Visible = true;
            lblProgress.Visible = true;
            this.AcceptButton = btnNext;
        
            _state.Index = 0;
            RenderCurrentQuestion();
        }

        private string PromptFullName()
        {
            using var f = new Form()
            {
                Text = "Katılımcı Bilgisi",
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterScreen,
                MinimizeBox = false,
                MaximizeBox = false,
                Width = 420,
                Height = 180
            };
            var lbl = new Label { Left = 16, Top = 24, Width = 360, Text = "Lütfen ad soyad giriniz:" };
            var tb = new TextBox { Left = 16, Top = 54, Width = 360 };
            var ok = new Button { Left = 216, Top = 94, Width = 80, Text = "Tamam", DialogResult = DialogResult.OK };
            var cancel = new Button { Left = 296, Top = 94, Width = 80, Text = "İptal", DialogResult = DialogResult.Cancel };
            f.Controls.Add(lbl);
            f.Controls.Add(tb);
            f.Controls.Add(ok);
            f.Controls.Add(cancel);
            f.AcceptButton = ok;
            f.CancelButton = cancel;
            var dr = f.ShowDialog();
            return dr == DialogResult.OK ? tb.Text : string.Empty;
        }

        private void RenderCurrentQuestion()
        {
            var total = _questions.Count;
            var index = _state.Index;
            progressBar.Value = (int)Math.Round((index) * 100.0 / Math.Max(1, total));
            lblProgress.Text = $"Soru {Math.Min(index + 1, total)}/{total} (%{progressBar.Value})";

            if (index >= 0 && index < total)
            {
                var q = _questions[index];
                
                // Şıkları karıştır (doğru cevap her zaman A olarak varsayılıyor)
                q.ShuffleOptions('A');
                
                lblQuestion.Text = q.Text;
                
                // Karıştırılmış şıkları göster
                if (q.ShuffledOptions.Count >= 4)
                {
                    rbA.Text = "A) " + q.ShuffledOptions[0].Text;
                    rbB.Text = "B) " + q.ShuffledOptions[1].Text;
                    rbC.Text = "C) " + q.ShuffledOptions[2].Text;
                    rbD.Text = "D) " + q.ShuffledOptions[3].Text;
                }
                else
                {
                    // Fallback - orijinal sıralama
                    rbA.Text = "A) " + q.OptionA;
                    rbB.Text = "B) " + q.OptionB;
                    rbC.Text = "C) " + q.OptionC;
                    rbD.Text = "D) " + q.OptionD;
                }

                rbA.Checked = rbB.Checked = rbC.Checked = rbD.Checked = false;
                var existing = _state.Answers.FirstOrDefault(a => a.Qid == q.Id);
                if (!existing.Equals(default))
                {
                    // Orijinal cevabı karıştırılmış pozisyona çevir
                    var shuffledChoice = q.GetShuffledChoice(existing.Choice);
                    switch (char.ToUpperInvariant(shuffledChoice))
                    {
                        case 'A': rbA.Checked = true; break;
                        case 'B': rbB.Checked = true; break;
                        case 'C': rbC.Checked = true; break;
                        case 'D': rbD.Checked = true; break;
                    }
                }

                btnBack.Enabled = index > 0;
                btnNext.Visible = true;
                btnReport.Visible = false;
            }
            else
            {
                ShowResults();
            }
        }

        private void ShowResults()
        {
            _state.RecalcScores();
            var top = _state.GetTopCategory();
            var table = $"Leader: {_state.Scores["Leader"]} | Manager: {_state.Scores["Manager"]} | Sales: {_state.Scores["Sales"]} | Support: {_state.Scores["Support"]}";
            lblQuestion.Text = "Test tamamlandı. Skorlar: " + table + "\nAna kategori: " + top + "\nKatılımcı: " + _state.FullName;
            rbA.Visible = rbB.Visible = rbC.Visible = rbD.Visible = false;
            btnNext.Visible = false;
            btnReport.Visible = true;
            progressBar.Value = 100;
            lblProgress.Text = $"Tamamlandı (%100)";
        }

        private char? GetSelectedOption()
        {
            if (rbA.Checked) return 'A';
            if (rbB.Checked) return 'B';
            if (rbC.Checked) return 'C';
            if (rbD.Checked) return 'D';
            return null;
        }

        private void SaveChoiceIfAny()
        {
            var total = _questions.Count;
            if (_state.Index >= 0 && _state.Index < total)
            {
                var q = _questions[_state.Index];
                var opt = GetSelectedOption();
                if (opt.HasValue)
                {
                    // Kullanıcının seçtiği karıştırılmış şıkı orijinal şık harfine çevir
                    var originalChoice = q.GetOriginalChoice(opt.Value);
                    _state.SetChoice(q.Id, originalChoice);
                    TryAppendLog(q.Id, originalChoice);
                }
            }
        }

        private void TryAppendLog(int qid, char choice)
        {
            try
            {
                var line = $"{qid};{choice}{Environment.NewLine}";
                File.AppendAllText(_logPath, line, Encoding.UTF8);
            }
            catch { }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (_state.Index > 0)
            {
                SaveChoiceIfAny();
                _state.Index--;
                rbA.Visible = rbB.Visible = rbC.Visible = rbD.Visible = true;
                RenderCurrentQuestion();
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            var sel = GetSelectedOption();
            if (!sel.HasValue)
            {
                MessageBox.Show("Lütfen bir seçenek işaretleyin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveChoiceIfAny();
            _state.Index++;
            if (_state.Index >= _questions.Count)
            {
                ShowResults();
            }
            else
            {
                RenderCurrentQuestion();
            }
        }

        private async void btnReport_Click(object sender, EventArgs e)
        {
            try
            {
                // Sonuclar klasörü ve dosya adları
                var baseForResults = GetSolutionRootOrExeDir();
                var resultsDir = Path.Combine(baseForResults, "sonuçlar");
                Directory.CreateDirectory(resultsDir);
                var safeName = string.Join(" ", (_state.FullName ?? "").Split(Path.GetInvalidFileNameChars())).Trim();
                if (string.IsNullOrWhiteSpace(safeName)) safeName = "rapor";

                var htmlPath = Path.Combine(resultsDir, $"{safeName}.html");
                var pdfPath = Path.Combine(resultsDir, $"{safeName}.pdf");

                // HTML oluştur
                var html = ReportService.BuildHtml(_state, _questions);
                File.WriteAllText(htmlPath, html, Encoding.UTF8);

                // PDF oluştur (WebView2 ile)
                try
                {
                    await ReportService.GeneratePdfAsync(html, pdfPath);
                }
                catch (Exception pdfEx)
                {
                    MessageBox.Show("PDF oluşturulamadı: " + pdfEx.Message + "\nSadece HTML oluşturuldu.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                MessageBox.Show($"Raporlar oluşturuldu:\n{htmlPath}\n{pdfPath}", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                try
                {
                    Process.Start(new ProcessStartInfo { FileName = htmlPath, UseShellExecute = true });
                }
                catch { }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Rapor oluşturulurken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Çalışma zamanı için: Eğer proje kökü (çözüm dosyası) bulunursa onu kullan,
        // aksi halde yürütülebilir dosyanın (exe) bulunduğu dizini kullan.
        private string GetSolutionRootOrExeDir()
        {
            try
            {
                var dir = new DirectoryInfo(AppContext.BaseDirectory);
                for (int i = 0; i <= 6 && dir != null; i++)
                {
                    var slnPath = Path.Combine(dir.FullName, "eczane_mulakat.sln");
                    if (File.Exists(slnPath)) return dir.FullName;
                    dir = dir.Parent;
                }
            }
            catch { }
            // Yayınlanmış exe senaryosunda BaseDirectory zaten hedef dizindir
            return AppContext.BaseDirectory;
        }

        private string ResolveQuestionsPath()
        {
            try
            {
                var dir = new DirectoryInfo(Application.StartupPath);
                for (int i = 0; i <= 6 && dir != null; i++)
                {
                    var candidate = Path.Combine(dir.FullName, "sorular.txt");
                    if (File.Exists(candidate)) return candidate;
                    dir = dir.Parent;
                }

                // Alternatif olarak BaseDirectory ve StartupPath üzerinden olası üst konumları dene
                var candidate2 = Path.GetFullPath(Path.Combine(Application.StartupPath, "..", "..", "..", "..", "sorular.txt"));
                if (File.Exists(candidate2)) return candidate2;
                var candidate3 = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "sorular.txt"));
                if (File.Exists(candidate3)) return candidate3;
            }
            catch { }
            return null;
        }

        #region Modern UI Paint Events

        // Gradient arka plan için pnlStart Paint event
        private void pnlStart_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;
            using (LinearGradientBrush brush = new LinearGradientBrush(
                panel.ClientRectangle,
                Color.FromArgb(52, 152, 219),  // Mavi
                Color.FromArgb(155, 89, 182),  // Mor
                LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(brush, panel.ClientRectangle);
            }
        }

        // Kart gölge efekti için pnlCard Paint event
        private void pnlCard_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Gölge efekti
            Rectangle shadowRect = new Rectangle(5, 5, panel.Width - 5, panel.Height - 5);
            using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(50, 0, 0, 0)))
            {
                g.FillRoundedRectangle(shadowBrush, shadowRect, 15);
            }

            // Ana kart
            Rectangle cardRect = new Rectangle(0, 0, panel.Width - 5, panel.Height - 5);
            using (SolidBrush cardBrush = new SolidBrush(Color.White))
            {
                g.FillRoundedRectangle(cardBrush, cardRect, 15);
            }

            // Kenar çizgisi
            using (Pen borderPen = new Pen(Color.FromArgb(230, 230, 230), 1))
            {
                g.DrawRoundedRectangle(borderPen, cardRect, 15);
            }
        }

        // TextBox için yuvarlatılmış kenar
        private void txtFullName_Paint(object sender, PaintEventArgs e)
        {
            TextBox textBox = sender as TextBox;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(0, 0, textBox.Width - 1, textBox.Height - 1);
            using (SolidBrush brush = new SolidBrush(textBox.BackColor))
            {
                g.FillRoundedRectangle(brush, rect, 8);
            }

            using (Pen pen = new Pen(Color.FromArgb(220, 220, 220), 1))
            {
                g.DrawRoundedRectangle(pen, rect, 8);
            }
        }

        // Button için yuvarlatılmış kenar ve gradient
        private void btnStart_Paint(object sender, PaintEventArgs e)
        {
            Button button = sender as Button;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(0, 0, button.Width - 1, button.Height - 1);
            
            // Gradient arka plan
            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect,
                Color.FromArgb(46, 204, 113),
                Color.FromArgb(39, 174, 96),
                LinearGradientMode.Vertical))
            {
                g.FillRoundedRectangle(brush, rect, 10);
            }

            // Metin çizimi
            using (SolidBrush textBrush = new SolidBrush(button.ForeColor))
            {
                StringFormat sf = new StringFormat();
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                g.DrawString(button.Text, button.Font, textBrush, rect, sf);
            }
        }

        // TextBox focus efektleri
        private void txtFullName_Enter(object sender, EventArgs e)
        {
            TextBox textBox = sender as TextBox;
            textBox.BackColor = Color.FromArgb(255, 255, 255);
            textBox.Invalidate();
        }

        private void txtFullName_Leave(object sender, EventArgs e)
        {
            TextBox textBox = sender as TextBox;
            textBox.BackColor = Color.FromArgb(248, 249, 250);
            textBox.Invalidate();
        }

        // Button hover efektleri
        private void btnStart_MouseEnter(object sender, EventArgs e)
        {
            Button button = sender as Button;
            button.BackColor = Color.FromArgb(39, 174, 96);
            button.Invalidate();
        }

        private void btnStart_MouseLeave(object sender, EventArgs e)
        {
            Button button = sender as Button;
            button.BackColor = Color.FromArgb(46, 204, 113);
            button.Invalidate();
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            try
            {
                // Ana dizindeki sorular.txt dosyasının yolunu belirle
                // Application.StartupPath: ...\eczane_mulakat\eczane_mulakat\bin\Debug\net8.0-windows
                // Hedef: ...\eczane mülakat\sorular.txt
                string txtPath = ResolveQuestionsPath();
                if (string.IsNullOrEmpty(txtPath) || !File.Exists(txtPath))
                {
                    MessageBox.Show("sorular.txt bulunamadı; admin paneli açılamıyor.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                
                QuestionManagerForm adminForm = new QuestionManagerForm(txtPath);
                adminForm.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Admin paneli açılırken hata: " + ex.Message, "Hata", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion
    }
}

// Extension methods for rounded rectangles
public static class GraphicsExtensions
{
    public static void FillRoundedRectangle(this Graphics graphics, Brush brush, Rectangle rect, int radius)
    {
        using (GraphicsPath path = GetRoundedRectanglePath(rect, radius))
        {
            graphics.FillPath(brush, path);
        }
    }

    public static void DrawRoundedRectangle(this Graphics graphics, Pen pen, Rectangle rect, int radius)
    {
        using (GraphicsPath path = GetRoundedRectanglePath(rect, radius))
        {
            graphics.DrawPath(pen, path);
        }
    }

    private static GraphicsPath GetRoundedRectanglePath(Rectangle rect, int radius)
    {
        GraphicsPath path = new GraphicsPath();
        int diameter = radius * 2;

        path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
        path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
        path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();

        return path;
    }
}

// ...
