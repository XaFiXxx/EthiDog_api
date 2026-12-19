using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace EthiDog.Api.Helpers;

public static class SlugHelper
{
    public static string Generate(string value)
    {
        // 1. Minuscules et espaces au début/à la fin
        string slug = value.Trim().ToLowerInvariant();

        // 2. Enlever les accents
        slug = RemoveAccents(slug);

        // 3. Tout ce qui n'est pas a-z ou 0-9 devient un tiret
        slug = Regex.Replace(slug, "[^a-z0-9]+", "-");

        // 4. Pas de tiret au début ni à la fin
        slug = slug.Trim('-');

        return slug;
    }

    private static string RemoveAccents(string value)
    {
        // Sépare chaque lettre de son accent : "é" devient "e" + "´"
        string decomposed = value.Normalize(NormalizationForm.FormD);

        var result = new StringBuilder();

        foreach (char c in decomposed)
        {
            // On garde tout sauf les accents
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
            {
                result.Append(c);
            }
        }

        return result.ToString();
    }
}