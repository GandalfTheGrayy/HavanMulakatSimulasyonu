using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
 using Microsoft.Web.WebView2.WinForms;
 using Microsoft.Web.WebView2.Core;

namespace eczane_mulakat
{
    public static class ReportService
    {
        public static string GenerateHtml(SessionState state, List<Question> questions)
        {
            return BuildHtml(state, questions);
        }

        public static string BuildHtml(SessionState state, List<Question> qs)
        {
            state.RecalcScores();
            string top = state.GetTopCategory();
            int totalQuestions = qs.Count;
            string dateStr = (state.AssessmentDate == default ? DateTime.Now : state.AssessmentDate)
                .ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
            string candidate = System.Net.WebUtility.HtmlEncode(state.FullName ?? string.Empty);

            IEnumerable<string> highlightsList = state.Highlights?.Any() == true ? state.Highlights!.AsEnumerable() : GetDefaultHighlights(top).AsEnumerable();
            IEnumerable<string> risksList = state.Risks?.Any() == true ? state.Risks!.AsEnumerable() : GetDefaultRisks(top).AsEnumerable();
            IEnumerable<string> nextStepsList = state.NextSteps?.Any() == true ? state.NextSteps!.AsEnumerable() : GetDefaultNextSteps(top).AsEnumerable();

            string b1Title = GetBehavioralTitle1(top);
            string b1Text = GetBehavioralText1(top);
            string b2Title = GetBehavioralTitle2(top);
            string b2Text = GetBehavioralText2(top);

            string styles = @"
<style>
@import url('https://fonts.googleapis.com/css2?family=Inter:wght@300;400;500;600;700&display=swap');

* {
    margin: 0;
    padding: 0;
    box-sizing: border-box;
}

body {
    font-family: 'Inter', -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif;
    line-height: 1.6;
    color: #2c3e50;
    background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
    min-height: 100vh;
    padding: 20px;
}

.report-container {
    max-width: 1200px;
    margin: 0 auto;
    background: white;
    border-radius: 20px;
    box-shadow: 0 25px 50px rgba(0,0,0,0.15);
    overflow: hidden;
}

.header {
    background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
    color: white;
    padding: 40px;
    text-align: center;
    position: relative;
    overflow: hidden;
}

.header::before {
    content: '';
    position: absolute;
    top: 0;
    left: 0;
    right: 0;
    bottom: 0;
    background: url('data:image/svg+xml,<svg xmlns=""http://www.w3.org/2000/svg"" viewBox=""0 0 100 100""><defs><pattern id=""grain"" width=""100"" height=""100"" patternUnits=""userSpaceOnUse""><circle cx=""50"" cy=""50"" r=""1"" fill=""%23ffffff"" opacity=""0.1""/></pattern></defs><rect width=""100"" height=""100"" fill=""url(%23grain)""/></svg>') repeat;
    opacity: 0.3;
}

.header h1 {
    font-size: 2.5rem;
    font-weight: 700;
    margin-bottom: 15px;
    position: relative;
    z-index: 1;
}

.header .subtitle {
    font-size: 1.1rem;
    margin-bottom: 10px;
    position: relative;
    z-index: 1;
    opacity: 0.95;
}

.category-badge {
    display: inline-block;
    padding: 8px 16px;
    border-radius: 25px;
    font-weight: 600;
    font-size: 0.9rem;
    text-transform: uppercase;
    letter-spacing: 1px;
    margin: 0 5px;
}

.leader-badge { background: #e74c3c; color: white; }
.manager-badge { background: #3498db; color: white; }
.sales-badge { background: #f39c12; color: white; }
.support-badge { background: #27ae60; color: white; }

.content {
    padding: 40px;
}
</style>";

            string categoryBadgeClass = top.ToLower() + "-badge";
            
            var sbPage = new StringBuilder();
            sbPage.Append("<!DOCTYPE html><html lang='tr'><head><meta charset='utf-8'><title>Eczane Rol Eğilimi Değerlendirme Raporu</title>" + styles + "</head><body>");
            
            sbPage.Append("<div class='report-container'>");
            
            // Header/Kapak
            sbPage.Append("<div class='header'>");
            sbPage.Append("<h1>🏥 Eczane Rol Eğilimi Değerlendirme Raporu</h1>");
            sbPage.Append($"<div class='subtitle'>Sonuç: <span class='category-badge {categoryBadgeClass}'>{top}</span></div>");
            sbPage.Append($"<div class='subtitle'><strong>Aday:</strong> {candidate} | <strong>Tarih:</strong> {dateStr} | <strong>Toplam Soru:</strong> {totalQuestions}</div>");
            sbPage.Append("</div>");

            sbPage.Append("<div class='content'>");

            // 2. Yönetici Özeti
            sbPage.Append("<section class='executive-summary'><h2>📋 Yönetici Özeti (" + top + ")</h2>");
            sbPage.Append("<p>" + ExecSummaryFor(top) + "</p>");
            sbPage.Append("</section>");

            // 3. Skor Görünümü
            sbPage.Append("<section class='scores-section'><h2>📊 Skor Görünümü</h2>");
            sbPage.Append(BuildScoresTable(state.Scores));
            sbPage.Append("<p class='muted'>" + ScoreLeadCommentFor(top) + "</p>");
            sbPage.Append("</section>");

            // 4. Davranışsal Yorumlar
            sbPage.Append("<section class='behavioral-section'><h2>🎯 Davranışsal Yorumlar (" + top + " Perspektifi)</h2>");
            sbPage.Append("<h3>" + b1Title + "</h3><p>" + b1Text + "</p>");
            sbPage.Append("<h3>" + b2Title + "</h3><p>" + b2Text + "</p>");
            sbPage.Append("</section>");

            // 5. Güçlü Yönler
            sbPage.Append("<section class='strengths-section'><h2>💪 Güçlü Yönler</h2>");
            sbPage.Append(BulletList(highlightsList));
            sbPage.Append("</section>");

            // 6. Gelişim Alanları
            sbPage.Append("<section class='risks-section'><h2>⚠️ Gelişim Alanları</h2>");
            sbPage.Append(BulletList(risksList));
            sbPage.Append("</section>");

            // 7. Somut Öneriler (Kısa Eylemler)
            sbPage.Append("<section class='actions-section'><h2>🚀 Somut Öneriler (Kısa Eylemler)</h2>");
            sbPage.Append(BulletList(nextStepsList));
            sbPage.Append("</section>");

            // 8. Soru Bazlı Seçimler
            sbPage.Append("<section><h2>📝 Soru Bazlı Seçimler</h2>");
            sbPage.Append(AnswersTable(state, qs));
            sbPage.Append("</section>");

            // 9. Ekler
            sbPage.Append("<section><h2>📎 Ekler</h2>");
            sbPage.Append(BulletList(new[] { "İç prosedür örnekleri", "Etik iletişim kılavuzu", "Kontrol listesi şablonları", "Arşiv planı ve belge akışı", "Standart iş akış kartları" }));
            sbPage.Append("</section>");

            sbPage.Append("</div>"); // content
            sbPage.Append("</div>"); // report-container
            sbPage.Append("</body></html>");
            return sbPage.ToString();
        }

        public static async Task GeneratePdfAsync(string html, string outPdfPath)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(outPdfPath) ?? AppContext.BaseDirectory);

            using var form = new Form
            {
                Width = 800,
                Height = 600,
                ShowInTaskbar = false,
                StartPosition = FormStartPosition.Manual,
                Location = new System.Drawing.Point(-32000, -32000)
            };

            var webView = new WebView2 { Dock = DockStyle.Fill };
            form.Controls.Add(webView);

            var tcsInit = new TaskCompletionSource();
             form.Load += async (s, e) =>
             {
                 try
                 {
                     // Eğer sabit (fixed) WebView2 runtime klasörü varsa onu kullan
                     var fixedRuntime = Path.Combine(AppContext.BaseDirectory, "WebView2FixedRuntime");
                     if (Directory.Exists(fixedRuntime))
                     {
                         var env = await CoreWebView2Environment.CreateAsync(browserExecutableFolder: fixedRuntime);
                         await webView.EnsureCoreWebView2Async(env);
                     }
                     else
                     {
                         await webView.EnsureCoreWebView2Async();
                     }
                     tcsInit.SetResult();
                 }
                 catch (Exception ex)
                 {
                     tcsInit.SetException(ex);
                 }
             };

            form.Show();
            await tcsInit.Task;

            var tcsNav = new TaskCompletionSource();
            webView.NavigationCompleted += (s, e) => tcsNav.SetResult();
            webView.NavigateToString(html);
            await tcsNav.Task;

            await Task.Delay(2000);

            try
            {
                await webView.CoreWebView2.PrintToPdfAsync(outPdfPath);
            }
            finally
            {
                form.Close();
            }
        }

        public static string BuildScoresTable(Dictionary<string, int> scores)
        {
            var sb = new StringBuilder();
            sb.Append("<table class='answers-table'>");
            sb.Append("<thead><tr><th>Kategori</th><th>Puan</th></tr></thead>");
            sb.Append("<tbody>");
            foreach (var kvp in scores.OrderByDescending(x => x.Value))
            {
                sb.Append($"<tr><td>{kvp.Key}</td><td>{kvp.Value}</td></tr>");
            }
            sb.Append("</tbody></table>");
            return sb.ToString();
        }

        public static string ScoreLeadCommentFor(string category)
        {
            return category switch
            {
                "Leader" => "Lider puanı; vizyon kurma, ekip hizalama ve kriz çerçevesi davranış örüntüleri nedeniyle önde.",
                "Manager" => "Manager puanı; akış tasarımı, görev netliği ve kayıt-takip disiplini ile öne çıkıyor.",
                "Sales" => "Sales puanı; empatik iletişim, ihtiyaç analizi ve çözüm kapatma becerileriyle önder.",
                "Support" => "Support puanı; düzen, doğruluk ve operasyonel istikrar davranışları sayesinde lider.",
                _ => string.Empty
            };
        }

        public static string ExecSummaryFor(string category)
        {
            return category switch
            {
                "Leader" => "Adayın eğilimi Lider. Bu, eczane pratiğinde ortak hedef ve güven veren iletişimle stratejik çerçeve kurma anlamına gelir. Kısa önerme: net bir vizyonu ekiple paylaşma, kriz anında tek sesli duruş ve hasta güvenliğini önceleme.",
                "Manager" => "Adayın eğilimi Yönetici. Bu, planlama, görev dağıtımı ve kayıt-takip disiplininin güçlü olduğu bir yaklaşımı yansıtır. Kısa önerme: akış kartları ve kontrol listeleriyle ölçülebilir süreçler kurma.",
                "Sales" => "Adayın eğilimi Satışçı. Bu, empatik ve açık bir iletişimle ihtiyaç analizini doğru yapma ve ikna gücünü etik çerçevede kullanma demektir. Kısa önerme: sade anlatım ve net kapanış.",
                "Support" => "Adayın eğilimi Destek. Bu, düzen, doğruluk ve kayıt disiplinine odaklanan istikrarlı bir uygulamayı yansıtır. Kısa önerme: belge akışı ve arşiv düzeninin sistematik sürdürülmesi.",
                _ => string.Empty
            };
        }

        public static string BulletList(IEnumerable<string> items)
        {
            var sb = new StringBuilder();
            sb.Append("<ul class='styled-list'>");
            foreach (var item in items)
            {
                sb.Append($"<li>{System.Net.WebUtility.HtmlEncode(item)}</li>");
            }
            sb.Append("</ul>");
            return sb.ToString();
        }

        public static string AnswersTable(SessionState state, List<Question> qs)
        {
            var sb = new StringBuilder();
            sb.Append("<table class='answers-table'><thead><tr><th>Soru</th><th>Seçim</th><th>Açıklama</th></tr></thead><tbody>");
            foreach (var a in state.Answers.OrderBy(x => x.Qid))
            {
                var q = qs.FirstOrDefault(q => q.Id == a.Qid);
                string chosenText = a.Choice switch
                {
                    'A' => q?.OptionA ?? string.Empty,
                    'B' => q?.OptionB ?? string.Empty,
                    'C' => q?.OptionC ?? string.Empty,
                    'D' => q?.OptionD ?? string.Empty,
                    _ => string.Empty
                };
                sb.Append($"<tr><td>{a.Qid}</td><td>{a.Choice}</td><td>{System.Net.WebUtility.HtmlEncode(chosenText)}</td></tr>");
            }
            sb.Append("</tbody></table>");
            sb.Append("<p class='note'><strong>Not:</strong> A=Leader, B=Manager, C=Sales, D=Support.</p>");
            return sb.ToString();
        }

        public static string[] GetDefaultHighlights(string category)
        {
            return category switch
            {
                "Leader" => new[] { "Vizyon kurma ve paylaşma", "Ekip motivasyonu", "Kriz yönetimi", "Stratejik düşünme" },
                "Manager" => new[] { "Planlama ve organizasyon", "Görev dağıtımı", "Kayıt ve takip", "Süreç yönetimi" },
                "Sales" => new[] { "Empatik iletişim", "İhtiyaç analizi", "İkna kabiliyeti", "Müşteri odaklılık" },
                "Support" => new[] { "Düzen ve disiplin", "Kayıt tutma", "Operasyonel istikrar", "Detay odaklılık" },
                _ => new[] { "Genel yetkinlikler" }
            };
        }

        public static string[] GetDefaultRisks(string category)
        {
            return category switch
            {
                "Leader" => new[] { "Süreç detaylarını gözden kaçırma", "Operasyonel takip eksikliği" },
                "Manager" => new[] { "Vizyon iletişimi zayıflığı", "Motivasyon eksikliği" },
                "Sales" => new[] { "Standart prosedürlere uyum", "Tutarlılık eksikliği" },
                "Support" => new[] { "İnisiyatif alma konusunda çekingenlik", "Önceliklendirme zorluğu" },
                _ => new[] { "Genel gelişim alanları" }
            };
        }

        public static string[] GetDefaultNextSteps(string category)
        {
            return category switch
            {
                "Leader" => new[] { "Kontrol listesi oluşturma", "Süreç dokümantasyonu", "Operasyonel takip sistemleri" },
                "Manager" => new[] { "Vizyon iletişimi eğitimi", "Motivasyon teknikleri", "Liderlik becerileri" },
                "Sales" => new[] { "Standart prosedür eğitimi", "Tutarlılık kontrolleri", "Politika uyum takibi" },
                "Support" => new[] { "İnisiyatif alma eğitimi", "Önceliklendirme teknikleri", "Karar verme becerileri" },
                _ => new[] { "Genel gelişim planı" }
            };
        }

        public static string GetBehavioralTitle1(string category)
        {
            return category switch
            {
                "Leader" => "Liderlik Davranışları",
                "Manager" => "Yöneticilik Davranışları", 
                "Sales" => "Satış Davranışları",
                "Support" => "Destek Davranışları",
                _ => "Davranışsal Özellikler"
            };
        }

        public static string GetBehavioralText1(string category)
        {
            return category switch
            {
                "Leader" => "Eczane ortamında liderlik davranışları; net vizyon belirleme, ekibi ortak hedef etrafında toplama ve kriz anlarında sakin kalarak yön verme şeklinde kendini gösterir.",
                "Manager" => "Yöneticilik davranışları; günlük operasyonları planlama, görevleri net şekilde dağıtma ve süreçleri kayıt altına alarak takip etme odaklıdır.",
                "Sales" => "Satış davranışları; müşteri ihtiyaçlarını empatiyle anlama, ürün/hizmetleri açık şekilde anlatma ve etik çerçevede ikna etme becerileriyle öne çıkar.",
                "Support" => "Destek davranışları; düzenli çalışma, kayıtları doğru tutma ve operasyonel istikrarı sağlama konularında güçlü performans gösterir.",
                _ => "Genel davranışsal özellikler değerlendirilmiştir."
            };
        }

        public static string GetBehavioralTitle2(string category)
        {
            return category switch
            {
                "Leader" => "Stratejik Yaklaşım",
                "Manager" => "Operasyonel Yaklaşım",
                "Sales" => "İletişimsel Yaklaşım", 
                "Support" => "Sistematik Yaklaşım",
                _ => "Genel Yaklaşım"
            };
        }

        public static string GetBehavioralText2(string category)
        {
            return category switch
            {
                "Leader" => "Stratejik yaklaşımda; uzun vadeli hedefler belirleme, ekibi bu hedefler doğrultusunda motive etme ve değişimlere hızla adapte olma konularında başarılıdır.",
                "Manager" => "Operasyonel yaklaşımda; günlük iş akışlarını optimize etme, kaynakları verimli kullanma ve performansı ölçülebilir hale getirme konularında etkilidir.",
                "Sales" => "İletişimsel yaklaşımda; müşteri beklentilerini anlama, çözüm odaklı öneriler sunma ve uzun vadeli ilişkiler kurma konularında yeteneklidir.",
                "Support" => "Sistematik yaklaşımda; belgelendirme, arşivleme ve standart prosedürlere uyum konularında disiplinli ve güvenilir performans sergiler.",
                _ => "Genel yaklaşım değerlendirilmiştir."
            };
        }
    }
}