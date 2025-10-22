using System;
using System.Collections.ObjectModel;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Interop;
using CopyboardManager.Models;

namespace CopyboardManager.Services
{
    /// <summary>
    /// 剪贴板服务，用于监听剪贴板变化并管理剪贴板历史
    /// </summary>
    public class ClipboardService
    {
        // Win32 API 常量
        private const int WM_CLIPBOARDUPDATE = 0x031D;
        private IntPtr _windowHandle;
        private HwndSource _hwndSource;

        // 剪贴板历史记录
        public ObservableCollection<ClipboardItem> ClipboardHistory { get; private set; }

        // 最大历史记录数
        private readonly int _maxHistoryItems;

        // JSON持久化服务
        private readonly JsonPersistenceService _persistenceService;

        // 单例实例
        private static ClipboardService _instance;
        private static readonly object _lock = new object();

        /// <summary>
        /// 获取剪贴板服务的单例实例
        /// </summary>
        public static ClipboardService Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new ClipboardService();
                        }
                    }
                }
                return _instance;
            }
        }

        /// <summary>
        /// 剪贴板内容变化事件
        /// </summary>
        public event EventHandler<ClipboardItem> ClipboardChanged;

        /// <summary>
        /// 私有构造函数，初始化剪贴板服务
        /// </summary>
        private ClipboardService()
        {
            ClipboardHistory = new ObservableCollection<ClipboardItem>();
            _maxHistoryItems = 50; // 默认最大历史记录数
            _persistenceService = new JsonPersistenceService();
        }

        /// <summary>
        /// 开始监听剪贴板变化
        /// </summary>
        /// <param name="window">主窗口实例</param>
        public void StartMonitoring(Window window)
        {
            if (window == null)
                throw new ArgumentNullException(nameof(window));

            // 确保在UI线程上执行
            if (window.Dispatcher.CheckAccess())
            {
                InitializeClipboardMonitoring(window);
            }
            else
            {
                window.Dispatcher.Invoke(() => InitializeClipboardMonitoring(window));
            }
        }

        /// <summary>
        /// 初始化剪贴板监听
        /// </summary>
        /// <param name="window">主窗口实例</param>
        private void InitializeClipboardMonitoring(Window window)
        {
            WindowInteropHelper wih = new WindowInteropHelper(window);
            _windowHandle = wih.Handle;
            _hwndSource = HwndSource.FromHwnd(_windowHandle);
            _hwndSource.AddHook(WndProc);

            // 添加窗口到剪贴板查看器链
            AddClipboardFormatListener(_windowHandle);
        }

        /// <summary>
        /// 停止监听剪贴板变化
        /// </summary>
        public void StopMonitoring()
        {
            if (_windowHandle != IntPtr.Zero)
            {
                RemoveClipboardFormatListener(_windowHandle);
                _hwndSource.RemoveHook(WndProc);
                _hwndSource = null;
                _windowHandle = IntPtr.Zero;
            }
        }

        /// <summary>
        /// 窗口消息处理函数
        /// </summary>
        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == WM_CLIPBOARDUPDATE)
            {
                OnClipboardChanged();
                handled = true;
            }
            return IntPtr.Zero;
        }

        /// <summary>
        /// 处理剪贴板变化事件
        /// </summary>
        private void OnClipboardChanged()
        {
            try
            {
                if (Clipboard.ContainsText())
                {
                    string text = Clipboard.GetText();
                    if (!string.IsNullOrEmpty(text))
                    {
                        // 创建新的剪贴板项目
                        var clipboardItem = new ClipboardItem(text, ClipboardContentType.Text);

                        // 添加到历史记录
                        AddToHistory(clipboardItem);

                        // 触发事件
                        ClipboardChanged?.Invoke(this, clipboardItem);
                    }
                }
                // 可以扩展支持其他类型的剪贴板内容，如图片等
            }
            catch (Exception ex)
            {
                // 处理异常，例如当其他程序锁定剪贴板时
                Console.WriteLine($"剪贴板访问错误: {ex.Message}");
            }
        }

        /// <summary>
        /// 添加项目到历史记录
        /// </summary>
        /// <param name="item">剪贴板项目</param>
        private async void AddToHistory(ClipboardItem item)
        {
            // 检查是否已存在相同内容
            for (int i = 0; i < ClipboardHistory.Count; i++)
            {
                if (ClipboardHistory[i].Content == item.Content)
                {
                    // 移除旧的相同内容
                    ClipboardHistory.RemoveAt(i);
                    break;
                }
            }

            // 添加到历史记录开头
            ClipboardHistory.Insert(0, item);

            // 如果超过最大数量，移除最旧的
            if (ClipboardHistory.Count > _maxHistoryItems)
            {
                ClipboardHistory.RemoveAt(ClipboardHistory.Count - 1);
            }

            // 自动保存历史记录
            await SaveHistoryAsync();
        }

        /// <summary>
        /// 清空历史记录
        /// </summary>
        public async void ClearHistory()
        {
            ClipboardHistory.Clear();
            await SaveHistoryAsync();
        }

        /// <summary>
        /// 将内容设置到剪贴板
        /// </summary>
        /// <param name="content">要设置的内容</param>
        public void SetClipboard(string content)
        {
            try
            {
                Clipboard.SetText(content);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"设置剪贴板内容错误: {ex.Message}");
            }
        }

        /// <summary>
        /// 将项目设置到剪贴板
        /// </summary>
        /// <param name="item">剪贴板项目</param>
        public void SetClipboard(ClipboardItem item)
        {
            if (item.ContentType == ClipboardContentType.Text)
            {
                SetClipboard(item.Content);
            }
            // 可以扩展支持其他类型
        }

        /// <summary>
        /// 加载剪贴板历史记录
        /// </summary>
        public async Task LoadHistoryAsync()
        {
            try
            {
                var history = await _persistenceService.LoadClipboardHistoryAsync();
                ClipboardHistory.Clear();
                foreach (var item in history)
                {
                    ClipboardHistory.Add(item);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"加载剪贴板历史记录错误: {ex.Message}");
            }
        }

        /// <summary>
        /// 保存剪贴板历史记录
        /// </summary>
        public async Task SaveHistoryAsync()
        {
            try
            {
                await _persistenceService.SaveClipboardHistoryAsync(ClipboardHistory);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"保存剪贴板历史记录错误: {ex.Message}");
            }
        }

        /// <summary>
        /// 清除历史记录并删除持久化文件
        /// </summary>
        public async Task ClearHistoryAsync()
        {
            ClipboardHistory.Clear();
            try
            {
                await _persistenceService.ClearSavedHistoryAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"清除持久化历史记录错误: {ex.Message}");
            }
        }

        #region Win32 API
        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool AddClipboardFormatListener(IntPtr hwnd);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool RemoveClipboardFormatListener(IntPtr hwnd);
        #endregion
    }
}