using System;
using System.Collections.Generic;
using System.Linq;

namespace eczane_mulakat
{
    public class Question
    {
        public int Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public string OptionA { get; set; } = string.Empty;
        public string OptionB { get; set; } = string.Empty;
        public string OptionC { get; set; } = string.Empty;
        public string OptionD { get; set; } = string.Empty;

        // Karıştırılmış şıklar için özellikler
        public List<ShuffledOption> ShuffledOptions { get; private set; } = new();
        public char CorrectAnswerInShuffled { get; private set; } = 'A';

        /// <summary>
        /// Şıkları rastgele karıştırır ve doğru cevabın yeni pozisyonunu belirler
        /// </summary>
        /// <param name="correctAnswer">Orijinal doğru cevap (A, B, C, D)</param>
        public void ShuffleOptions(char correctAnswer)
        {
            var random = new Random();
            
            // Orijinal şıkları liste halinde hazırla
            var options = new List<ShuffledOption>
            {
                new ShuffledOption { OriginalLetter = 'A', Text = OptionA },
                new ShuffledOption { OriginalLetter = 'B', Text = OptionB },
                new ShuffledOption { OriginalLetter = 'C', Text = OptionC },
                new ShuffledOption { OriginalLetter = 'D', Text = OptionD }
            };

            // Şıkları karıştır
            ShuffledOptions = options.OrderBy(x => random.Next()).ToList();

            // Doğru cevabın yeni pozisyonunu bul
            var correctOption = ShuffledOptions.FirstOrDefault(o => o.OriginalLetter == char.ToUpperInvariant(correctAnswer));
            if (correctOption != null)
            {
                var newIndex = ShuffledOptions.IndexOf(correctOption);
                CorrectAnswerInShuffled = (char)('A' + newIndex);
            }
            else
            {
                CorrectAnswerInShuffled = 'A'; // Fallback
            }
        }

        /// <summary>
        /// Kullanıcının seçtiği şıktan orijinal şık harfini döndürür
        /// </summary>
        /// <param name="selectedChoice">Kullanıcının seçtiği şık (A, B, C, D)</param>
        /// <returns>Orijinal şık harfi</returns>
        public char GetOriginalChoice(char selectedChoice)
        {
            var index = char.ToUpperInvariant(selectedChoice) - 'A';
            if (index >= 0 && index < ShuffledOptions.Count)
            {
                return ShuffledOptions[index].OriginalLetter;
            }
            return selectedChoice; // Fallback
        }

        /// <summary>
        /// Orijinal şık harfinden karıştırılmış pozisyonu döndürür
        /// </summary>
        /// <param name="originalChoice">Orijinal şık harfi</param>
        /// <returns>Karıştırılmış pozisyondaki şık harfi</returns>
        public char GetShuffledChoice(char originalChoice)
        {
            var option = ShuffledOptions.FirstOrDefault(o => o.OriginalLetter == char.ToUpperInvariant(originalChoice));
            if (option != null)
            {
                var index = ShuffledOptions.IndexOf(option);
                return (char)('A' + index);
            }
            return originalChoice; // Fallback
        }
    }

    public class ShuffledOption
    {
        public char OriginalLetter { get; set; }
        public string Text { get; set; } = string.Empty;
    }
}