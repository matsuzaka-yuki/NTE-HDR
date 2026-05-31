using System.Windows;
using System.Windows.Input;

namespace NTEHDR;

public partial class RenoDxGuideWindow : Window
{
    public RenoDxGuideWindow()
    {
        InitializeComponent();
    }

    private void BtnClose_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton == MouseButton.Left) DragMove();
    }
}
