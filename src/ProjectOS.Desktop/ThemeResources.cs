using System.ComponentModel;
using System.Windows;

namespace ProjectOS.Desktop;

internal sealed class ThemeResources : IDisposable
{
    private readonly ResourceDictionary resources;
    private ResourceDictionary? palette;
    private bool dark;

    public ThemeResources(ResourceDictionary resources)
    {
        this.resources = resources;
        SystemParameters.StaticPropertyChanged += OnSystemParametersChanged;
        Apply();
    }

    public void SetDark(bool value)
    {
        dark = value;
        Apply();
    }

    private void OnSystemParametersChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(SystemParameters.HighContrast))
        {
            Apply();
        }
    }

    private void Apply()
    {
        var name = SystemParameters.HighContrast ? "HighContrast" : dark ? "Dark" : "Light";
        var next = new ResourceDictionary { Source = new Uri($"Themes/Colors.{name}.xaml", UriKind.Relative) };
        var dictionaries = resources.MergedDictionaries;
        if (palette is null)
        {
            dictionaries.Add(next);
        }
        else
        {
            dictionaries[dictionaries.IndexOf(palette)] = next;
        }

        palette = next;
    }

    public void Dispose() => SystemParameters.StaticPropertyChanged -= OnSystemParametersChanged;
}
