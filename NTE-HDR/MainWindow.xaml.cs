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
    private bool _renoDxEnabled;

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
        _renoDxEnabled = _settings.RenoDxEnabled;
        TxtGamePath.Text = _settings.GameRootPath;
        UpdateToggleVisual();
        UpdateRenoToggleVisual();
        UpdateRenoStatus(!string.IsNullOrEmpty(_settings.GameRootPath) && RenoDxService.IsDeployed(_settings.GameRootPath));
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

    private void BtnRenoGuide_Click(object sender, MouseButtonEventArgs e)
    {
        new RenoDxGuideWindow().ShowDialog();
    }

    private void ToggleRenoDx_Click(object sender, MouseButtonEventArgs e)
    {
        _renoDxEnabled = !_renoDxEnabled;
        _settings.RenoDxEnabled = _renoDxEnabled;
        UpdateRenoToggleVisual();

        if (_renoDxEnabled)
        {
            var gamePath = TxtGamePath.Text.Trim();
            if (string.IsNullOrEmpty(gamePath))
            {
                ShowMessage("请先选择游戏目录", false);
                return;
            }
            try
            {
                RenoDxService.Deploy(gamePath);
                UpdateRenoStatus(true);
                ShowMessage("RenoDX 插件已部署", true);
            }
            catch (Exception ex)
            {
                ShowMessage($"部署失败: {ex.Message}", false);
            }
        }
        else
        {
            var gamePath = TxtGamePath.Text.Trim();
            if (!string.IsNullOrEmpty(gamePath) && RenoDxService.IsDeployed(gamePath))
            {
                RenoDxService.Undeploy(gamePath);
                UpdateRenoStatus(false);
                ShowMessage("RenoDX 插件已取消部署", true);
            }
            else
            {
                UpdateRenoStatus(false);
            }
        }
    }

    private void BtnBrowseGame_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            ValidateNames = false,
            CheckFileExists = false,
            CheckPathExists = true,
            FileName = "选择此文件夹",
            Title = "选择游戏根目录（HT/Binaries/Win64）"
        };

        if (!string.IsNullOrEmpty(TxtGamePath.Text))
        {
            try
            {
                var dir = TxtGamePath.Text.Trim();
                if (System.IO.Directory.Exists(dir))
                    dialog.InitialDirectory = dir;
            }
            catch { }
        }

        if (dialog.ShowDialog() == true)
        {
            var dir = System.IO.Path.GetDirectoryName(dialog.FileName);
            if (!string.IsNullOrEmpty(dir))
            {
                TxtGamePath.Text = dir;
                _settings.GameRootPath = dir;
                UpdateRenoStatus(RenoDxService.IsDeployed(dir));
            }
        }
    }

    private void UpdateRenoToggleVisual()
    {
        if (_renoDxEnabled)
        {
            ToggleRenoDx.Background = new SolidColorBrush(Color.FromRgb(0x1A, 0x1A, 0x1A));
            ToggleRenoThumb.HorizontalAlignment = HorizontalAlignment.Right;
            ToggleRenoThumb.Margin = new Thickness(0, 2, 2, 2);
        }
        else
        {
            ToggleRenoDx.Background = new SolidColorBrush(Color.FromRgb(0xDD, 0xDD, 0xDD));
            ToggleRenoThumb.HorizontalAlignment = HorizontalAlignment.Left;
            ToggleRenoThumb.Margin = new Thickness(2, 2, 0, 2);
        }
    }

    private void UpdateRenoStatus(bool deployed)
    {
        if (deployed)
        {
            StatusRenoDot.Background = new SolidColorBrush(Color.FromRgb(0x1A, 0x1A, 0x1A));
            TxtStatusReno.Text = "已部署";
            TxtStatusReno.Foreground = new SolidColorBrush(Color.FromRgb(0x1A, 0x1A, 0x1A));
        }
        else
        {
            StatusRenoDot.Background = new SolidColorBrush(Color.FromRgb(0xCC, 0xCC, 0xCC));
            TxtStatusReno.Text = "未部署";
            TxtStatusReno.Foreground = new SolidColorBrush(Color.FromRgb(0xAA, 0xAA, 0xAA));
        }
    }

    private void SavePath()
    {
        _settings.EngineIniPath = TxtPath.Text.Trim();
        _settings.GameRootPath = TxtGamePath.Text.Trim();
        _settings.RenoDxEnabled = _renoDxEnabled;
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
