using Scriban;
using Scriban.Runtime;

namespace beven.wedding.functions.Infrastructure.TemplateRender;

public static class TemplateRenderer
{
    public static string RenderTemplate(string templateString, Dictionary<string, string> arguments)
    {
        var scriptObject = new ScriptObject();
        foreach (var (key, value) in arguments)
        {
            scriptObject.Add(key, value);
        }
        
        var context  = new TemplateContext();
        context.PushGlobal(scriptObject);
        
        var template = Template.Parse(templateString);

        return template.Render(new TemplateContext());
    }
}