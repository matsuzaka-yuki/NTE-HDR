using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Win32;

namespace NTEHDR;

public partial class MainWindow : Window
{
    private AppSettings _settings;
    private bool _fileLockEnabled;

    public MainWindow()
    {
        _settings = AppSettings.Load();
        InitializeComponent();
        InitializeControls();
    }

    private void InitializeControls()
    {
        TxtPath.Text = _settings.EngineIniPath;
        _fileLockEnabled = _settings.FileLock;
        UpdateToggleVisual();
        RefreshStatus();
    }

    private void RefreshStatus()
    {
        var path = TxtPath.Text.Trim();
        if (string.IsNullOrEmpty(path))
        {
            UpdateStatus(false, "未设置路径");
            return;
        }

        if (!System.IO.File.Exists(path))
        {
            UpdateStatus(false, "文件不存在");
            return;
        }

        var config = HdrConfigService.ReadCurrentConfig(path);
        if (config.EnableHDR)
        {
            UpdateStatus(true, "HDR 已开启");
            SliderMaxLum.Value = config.MaxLuminance;
            SliderUILevel.Value = config.UILevel;
            SliderMidLum.Value = config.MidLuminance;
        }
        else
        {
            UpdateStatus(false, "HDR 已关闭");
        }
    }

    private void UpdateStatus(bool enabled, string status)
    {
        StatusDot.Background = enabled
            ? new SolidColorBrush(Color.FromRgb(0x1A, 0x1A, 0x1A))
            : new SolidColorBrush(Color.FromRgb(0xCC, 0xCC, 0xCC));

        TxtStatus.Text = status;
        TxtStatus.Foreground = enabled
            ? new SolidColorBrush(Color.FromRgb(0x1A, 0x1A, 0x1A))
            : new SolidColorBrush(Color.FromRgb(0xAA, 0xAA, 0xAA));
    }

    private void BtnEnable_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var path = TxtPath.Text.Trim();
            if (string.IsNullOrEmpty(path))
            {
                ShowMessage("请先设置 Engine.ini 路径", false);
                return;
            }

            var config = new HdrConfig
            {
                EnableHDR = true,
                UILevel = SliderUILevel.Value,
                MaxLuminance = SliderMaxLum.Value,
                MidLuminance = SliderMidLum.Value,
            };

            HdrConfigService.EnableHdr(path, config);
            if (_fileLockEnabled)
                HdrConfigService.SetReadOnly(path);
            RefreshStatus();
            ShowMessage("HDR 已开启", true);
        }
        catch (Exception ex)
        {
            ShowMessage($"开启失败: {ex.Message}", false);
        }
    }

    private void BtnDisable_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var path = TxtPath.Text.Trim();
            if (string.IsNullOrEmpty(path))
            {
                ShowMessage("请先设置 Engine.ini 路径", false);
                return;
            }

            HdrConfigService.DisableHdr(path);
            HdrConfigService.ClearReadOnly(path);
            RefreshStatus();
            ShowMessage("HDR 已关闭", true);
        }
        catch (Exception ex)
        {
            ShowMessage($"关闭失败: {ex.Message}", false);
        }
    }

    private void BtnRefresh_Click(object sender, RoutedEventArgs e) => RefreshStatus();

    private void BtnBrowse_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Filter = "INI 文件|Engine.ini|所有文件|*.*",
            FileName = "Engine.ini",
            Title = "选择 Engine.ini 文件"
        };

        if (!string.IsNullOrEmpty(TxtPath.Text))
        {
            try
            {
                var dir = System.IO.Path.GetDirectoryName(TxtPath.Text);
                if (dir != null && System.IO.Directory.Exists(dir))
                    dialog.InitialDirectory = dir;
            }
            catch { }
        }

        if (dialog.ShowDialog() == true)
        {
            TxtPath.Text = dialog.FileName;
            SavePath();
            RefreshStatus();
        }
    }

    private void BtnClose_Click(object sender, RoutedEventArgs e)
    {
        SavePath();
        Application.Current.Shutdown();
    }

    private void BtnMinimize_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;

    private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton == MouseButton.Left) DragMove();
    }

    private void SliderMaxLum_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (TxtMaxLum != null) TxtMaxLum.Text = $"{e.NewValue:F0} nits";
    }

    private void SliderUILevel_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (TxtUILevel != null) TxtUILevel.Text = $"{e.NewValue:F1}";
    }

    private void SliderMidLum_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (TxtMidLum != null) TxtMidLum.Text = $"{e.NewValue:F0}";
    }

    private void ToggleFileLock_Click(object sender, MouseButtonEventArgs e)
    {
        _fileLockEnabled = !_fileLockEnabled;
        _settings.FileLock = _fileLockEnabled;
        UpdateToggleVisual();

        var path = TxtPath.Text.Trim();
        if (!string.IsNullOrEmpty(path) && System.IO.File.Exists(path))
        {
            try
            {
                if (_fileLockEnabled && HdrConfigService.IsHdrEnabled(path))
                    HdrConfigService.SetReadOnly(path);
                else
                    HdrConfigService.ClearReadOnly(path);
            }
            catch { }
        }
    }

    private void UpdateToggleVisual()
    {
        if (_fileLockEnabled)
        {
            ToggleFileLock.Background = new SolidColorBrush(Color.FromRgb(0x1A, 0x1A, 0x1A));
            ToggleThumb.HorizontalAlignment = HorizontalAlignment.Right;
            ToggleThumb.Margin = new Thickness(0, 2, 2, 2);
        }
        else
        {
            ToggleFileLock.Background = new SolidColorBrush(Color.FromRgb(0xDD, 0xDD, 0xDD));
            ToggleThumb.HorizontalAlignment = HorizontalAlignment.Left;
            ToggleThumb.Margin = new Thickness(2, 2, 0, 2);
        }
    }

    private void SavePath()
    {
        _settings.EngineIniPath = TxtPath.Text.Trim();
        _settings.Save();
    }

    private void ShowMessage(string text, bool success)
    {
        ToastLayer.Children.Clear();

        var toast = new Border
        {
            CornerRadius = new CornerRadius(8),
            Padding = new Thickness(20, 10, 20, 10),
            Background = new SolidColorBrush(success ? Color.FromRgb(0x1A, 0x1A, 0x1A) : Color.FromRgb(0xCC, 0x33, 0x33)),
            Effect = new System.Windows.Media.Effects.DropShadowEffect
            {
                BlurRadius = 12,
                ShadowDepth = 2,
                Opacity = 0.2,
                Color = Colors.Black
            }
        };

        toast.Child = new TextBlock
        {
            Text = text,
            Foreground = new SolidColorBrush(Colors.White),
            FontSize = 13,
            FontWeight = FontWeights.Medium,
            FontFamily = new FontFamily("pack://application:,,,/Fonts/#萝莉体 第二版"),
        };

        ToastLayer.Children.Add(toast);

        var timer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
        timer.Tick += (_, _) => { timer.Stop(); ToastLayer.Children.Remove(toast); };
        timer.Start();
    }

    protected override void OnClosed(EventArgs e)
    {
        SavePath();
        base.OnClosed(e);
    }
}
