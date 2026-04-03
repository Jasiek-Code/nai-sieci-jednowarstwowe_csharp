using System.Globalization;
using System.Text;

namespace nai_sieci_jednowarstwowe;

public class TextVectorizer
{
    public static double[] TextToVector(string text)
    {
        var vector = new double[26];
        var totalLetters = 0;
        
        text = text.ToLowerInvariant();
        text = RemoveDiacritics(text);

        // Zliczanie wystąpień liter
        foreach (var c in text)
        {
            if (c >= 'a' && c <= 'z')
            {
                var index = c - 'a';
                vector[index]++;
                totalLetters++;
            }
        }

        // dzielenie przez całkowitą liczbę liter
        if (totalLetters > 0)
        {
            for (var i = 0; i < 26; i++)
            {
                vector[i] /= totalLetters;
            }
        }

        return vector;
    }
    
    private static string RemoveDiacritics(string text)
    {
        var normalizedString = text.Normalize(NormalizationForm.FormD);
        var stringBuilder = new StringBuilder(capacity: normalizedString.Length);

        foreach (var c in normalizedString)
        {
            var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
            if (unicodeCategory != UnicodeCategory.NonSpacingMark)
            {
                stringBuilder.Append(c);
            }
        }
        
        return stringBuilder.ToString()
            .Normalize(NormalizationForm.FormC)
            .Replace("ł", "l").Replace("Ł", "L");
    }
}