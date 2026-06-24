namespace BarbaAgenda.BLL.Reports.Components;

public static class TemplateRenderer
{
    public static string Render(string template, Dictionary<string, string> data)
    {
        foreach (var item in data)
        {
            template = template.Replace($"{{{{{item.Key}}}}}", item.Value);
        }

        return template;
    }
}