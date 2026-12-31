using System.Windows;
using System.Windows.Input;

namespace PaneKiteX;

public partial class Sponsor : Window
{
    public Sponsor() => InitializeComponent();
    void HandleKey(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape) Close();
    }
}
