using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using CopyboardManager.Services;

namespace CopyboardManager;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private readonly ClipboardService _clipboardService;

    public MainWindow()
    {
        InitializeComponent();
        _clipboardService = ClipboardService.Instance;
    }

    /// <summary>
    /// 窗口加载事件
    /// </summary>
    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        // 开始监听剪贴板
        _clipboardService.StartMonitoring(this);
    }

    /// <summary>
    /// 窗口关闭事件
    /// </summary>
    private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
    {
        // 停止监听剪贴板
        _clipboardService.StopMonitoring();
    }
}

/// <summary>
/// 日期时间转字符串转换器
/// </summary>
public class DateTimeToStringConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is DateTime dateTime)
        {
            // 如果是今天，只显示时间
            if (dateTime.Date == DateTime.Today)
            {
                return $"今天 {dateTime:HH:mm:ss}";
            }
            // 如果是昨天，显示昨天和时间
            else if (dateTime.Date == DateTime.Today.AddDays(-1))
            {
                return $"昨天 {dateTime:HH:mm:ss}";
            }
            // 否则显示完整日期和时间
            else
            {
                return dateTime.ToString("yyyy-MM-dd HH:mm:ss");
            }
        }
        return string.Empty;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}