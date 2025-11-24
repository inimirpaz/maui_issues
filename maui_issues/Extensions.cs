namespace maui_issues;

public class MyExtension : IMarkupExtension<Color>
{
    public Color Source { get; set; }

    public Color ProvideValue(IServiceProvider serviceProvider)
    {
        return Source;
    }

    object IMarkupExtension.ProvideValue(IServiceProvider serviceProvider)
    {
        return (this as IMarkupExtension<Color>).ProvideValue(serviceProvider);
    }
}