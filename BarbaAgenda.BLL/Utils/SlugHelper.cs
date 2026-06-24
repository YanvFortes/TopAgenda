namespace BarbaAgenda.BLL.Utils;

public class SlugHelper
{
    public static string GerarSlug(string nome)
    {
        var slug = nome.Trim().ToLowerInvariant();

        slug = System.Text.RegularExpressions.Regex
            .Replace(slug, @"[^a-z0-9]+", "-")
            .Trim('-');

        return slug;
    }
}
