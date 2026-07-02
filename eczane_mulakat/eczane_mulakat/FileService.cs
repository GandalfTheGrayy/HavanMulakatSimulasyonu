using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace eczane_mulakat
{
    public static class FileService
    {
        public static List<Question> LoadQuestions(string path)
        {
            if (!File.Exists(path))
            {
                throw new FileNotFoundException($"sorular.txt bulunamadı: {path}");
            }

            var rawLines = File.ReadAllLines(path, Encoding.UTF8).ToList();
            // İlk olarak boru (|) ayracına göre tek satırlı formatı dene; olmazsa çok satırlı A/B/C/D formatını uygula.
            var pipeFormatLines = rawLines.Where(l => !string.IsNullOrWhiteSpace(l) && l.Contains("|")).ToList();
            var list = new List<Question>();

            if (pipeFormatLines.Count >= 20)
            {
                int id = 1;
                foreach (var raw in pipeFormatLines.Take(20))
                {
                    var parts = raw.Split('|');
                    if (parts.Length < 5) continue;
                    list.Add(new Question
                    {
                        Id = id++,
                        Text = parts[0].Trim(),
                        OptionA = parts[1].Trim(),
                        OptionB = parts[2].Trim(),
                        OptionC = parts[3].Trim(),
                        OptionD = parts[4].Trim()
                    });
                }
            }
            else
            {
                // Çok satırlı format: "Soru X –" başlık satırı, sonra açıklama satırları, ardından A)/B)/C)/D) seçenekleri
                int id = 1;
                for (int i = 0; i < rawLines.Count && id <= 20; i++)
                {
                    var line = (rawLines[i] ?? string.Empty).Trim();
                    if (!line.Contains("Soru ") || !line.Contains("–"))
                        continue;

                    // Soru metnini topla (başlık ve açıklama satırları)
                    var sbText = new StringBuilder();
                    
                    // Başlık satırından soru metnini ayır (– karakterinden sonrası)
                    var parts = line.Split('–');
                    if (parts.Length > 1)
                    {
                        sbText.Append(parts[1].Trim());
                    }
                    
                    int j = i + 1;
                    while (j < rawLines.Count && !StartsWithOption(rawLines[j]))
                    {
                        var t = rawLines[j].Trim();
                        if (!string.IsNullOrEmpty(t) && !t.StartsWith("(Eşleştirme:"))
                        {
                            if (sbText.Length > 0)
                                sbText.Append(" ");
                            sbText.Append(t);
                        }
                        j++;
                    }

                    // A/B/C/D seçeneklerini oku
                    string a = string.Empty, b = string.Empty, c = string.Empty, d = string.Empty;
                    if (j < rawLines.Count && rawLines[j].Trim().StartsWith("A)", StringComparison.OrdinalIgnoreCase))
                        a = CleanOption(rawLines[j], 'A');
                    j++;
                    if (j < rawLines.Count && rawLines[j].Trim().StartsWith("B)", StringComparison.OrdinalIgnoreCase))
                        b = CleanOption(rawLines[j], 'B');
                    j++;
                    if (j < rawLines.Count && rawLines[j].Trim().StartsWith("C)", StringComparison.OrdinalIgnoreCase))
                        c = CleanOption(rawLines[j], 'C');
                    j++;
                    if (j < rawLines.Count && rawLines[j].Trim().StartsWith("D)", StringComparison.OrdinalIgnoreCase))
                        d = CleanOption(rawLines[j], 'D');

                    if (!string.IsNullOrWhiteSpace(a) && !string.IsNullOrWhiteSpace(b) && !string.IsNullOrWhiteSpace(c) && !string.IsNullOrWhiteSpace(d))
                    {
                        list.Add(new Question
                        {
                            Id = id++,
                            Text = sbText.ToString().Trim(),
                            OptionA = a,
                            OptionB = b,
                            OptionC = c,
                            OptionD = d
                        });
                        // Bir sonraki döngüde aramaya j’den devam edebilmek için i’yi ilerlet
                        i = j;
                    }
                }
            }

            return list;
        }

        private static bool StartsWithOption(string? s)
        {
            if (string.IsNullOrWhiteSpace(s)) return false;
            var t = s.TrimStart();
            return t.StartsWith("A)", StringComparison.OrdinalIgnoreCase)
                || t.StartsWith("B)", StringComparison.OrdinalIgnoreCase)
                || t.StartsWith("C)", StringComparison.OrdinalIgnoreCase)
                || t.StartsWith("D)", StringComparison.OrdinalIgnoreCase);
        }

        private static string CleanOption(string s, char letter)
        {
            var t = s.Trim();
            // "A) ", "B) " vb. önekleri kaldır
            var prefix = letter + ")";
            if (t.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                t = t.Substring(prefix.Length).Trim();
            }
            // Sondaki parantez açıklamasını (örn. (Lider)) kaldır
            if (t.EndsWith(")"))
            {
                int p = t.LastIndexOf('(');
                if (p >= 0)
                {
                    t = t.Substring(0, p).TrimEnd();
                }
            }
            return t;
        }

        public static void SaveQuestions(List<Question> questions, string path)
        {
            try
            {
                var lines = new List<string>();
                
                foreach (var question in questions)
                {
                    // Çok satırlı format kullanarak kaydet
                    lines.Add($"Soru {question.Id}");
                    lines.Add(question.Text);
                    lines.Add($"A) {question.OptionA} (Lider)");
                    lines.Add($"B) {question.OptionB} (Yönetici)");
                    lines.Add($"C) {question.OptionC} (Satışçı)");
                    lines.Add($"D) {question.OptionD} (Destek)");
                    lines.Add(""); // Boş satır ekle
                }
                
                File.WriteAllLines(path, lines, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                throw new Exception($"Sorular kaydedilirken hata oluştu: {ex.Message}");
            }
        }
    }
}