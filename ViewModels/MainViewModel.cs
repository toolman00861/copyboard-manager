using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using CopyboardManager.Models;
using CopyboardManager.Services;

namespace CopyboardManager.ViewModels
{
    /// <summary>
    /// 主窗口的视图模型
    /// </summary>
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly ClipboardService _clipboardService;
        private ClipboardItem _selectedItem;

        /// <summary>
        /// 剪贴板历史记录
        /// </summary>
        public ObservableCollection<ClipboardItem> ClipboardHistory => _clipboardService.ClipboardHistory;

        /// <summary>
        /// 当前选中的剪贴板项目
        /// </summary>
        public ClipboardItem SelectedItem
        {
            get => _selectedItem;
            set
            {
                if (_selectedItem != value)
                {
                    _selectedItem = value;
                    OnPropertyChanged();
                    // 当选择改变时，可以更新命令的可执行状态
                    (CopyCommand as RelayCommand)?.RaiseCanExecuteChanged();
                    (DeleteCommand as RelayCommand)?.RaiseCanExecuteChanged();
                }
            }
        }

        /// <summary>
        /// 复制命令
        /// </summary>
        public ICommand CopyCommand { get; }

        /// <summary>
        /// 删除命令
        /// </summary>
        public ICommand DeleteCommand { get; }

        /// <summary>
        /// 清空历史命令
        /// </summary>
        public ICommand ClearHistoryCommand { get; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public MainViewModel()
        {
            _clipboardService = ClipboardService.Instance;
            
            // 初始化命令
            CopyCommand = new RelayCommand(CopySelectedItem, CanCopySelectedItem);
            DeleteCommand = new RelayCommand(DeleteSelectedItem, CanDeleteSelectedItem);
            ClearHistoryCommand = new RelayCommand(ClearHistory);

            // 订阅剪贴板变化事件
            _clipboardService.ClipboardChanged += OnClipboardChanged;

            // 异步加载历史记录
            _ = LoadHistoryAsync();
        }

        /// <summary>
        /// 异步加载历史记录
        /// </summary>
        private async Task LoadHistoryAsync()
        {
            await _clipboardService.LoadHistoryAsync();
            OnPropertyChanged(nameof(ClipboardHistory));
        }

        /// <summary>
        /// 处理剪贴板变化事件
        /// </summary>
        private void OnClipboardChanged(object sender, ClipboardItem e)
        {
            // 通知UI更新
            OnPropertyChanged(nameof(ClipboardHistory));
        }

        /// <summary>
        /// 复制选中项目到剪贴板
        /// </summary>
        private void CopySelectedItem(object parameter)
        {
            if (SelectedItem != null)
            {
                _clipboardService.SetClipboard(SelectedItem);
            }
        }

        /// <summary>
        /// 检查是否可以复制选中项目
        /// </summary>
        private bool CanCopySelectedItem(object parameter)
        {
            return SelectedItem != null;
        }

        /// <summary>
        /// 删除选中的项目
        /// </summary>
        private void DeleteSelectedItem(object parameter)
        {
            if (SelectedItem != null)
            {
                ClipboardHistory.Remove(SelectedItem);
                SelectedItem = null;
            }
        }

        /// <summary>
        /// 检查是否可以删除选中项目
        /// </summary>
        private bool CanDeleteSelectedItem(object parameter)
        {
            return SelectedItem != null;
        }

        /// <summary>
        /// 清空历史记录
        /// </summary>
        private void ClearHistory(object parameter)
        {
            _clipboardService.ClearHistory();
            SelectedItem = null;
        }

        /// <summary>
        /// 属性变化事件
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// 触发属性变化事件
        /// </summary>
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    /// <summary>
    /// 命令实现类
    /// </summary>
    public class RelayCommand : ICommand
    {
        private readonly Action<object> _execute;
        private readonly Predicate<object> _canExecute;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="execute">执行方法</param>
        public RelayCommand(Action<object> execute) : this(execute, null) { }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="execute">执行方法</param>
        /// <param name="canExecute">可执行条件方法</param>
        public RelayCommand(Action<object> execute, Predicate<object> canExecute)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        /// <summary>
        /// 可执行状态变化事件
        /// </summary>
        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        /// <summary>
        /// 检查命令是否可执行
        /// </summary>
        public bool CanExecute(object parameter)
        {
            return _canExecute == null || _canExecute(parameter);
        }

        /// <summary>
        /// 执行命令
        /// </summary>
        public void Execute(object parameter)
        {
            _execute(parameter);
        }

        /// <summary>
        /// 触发可执行状态变化事件
        /// </summary>
        public void RaiseCanExecuteChanged()
        {
            CommandManager.InvalidateRequerySuggested();
        }
    }
}