using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using CopyboardManager.Models;

namespace CopyboardManager.Controls
{
    /// <summary>
    /// ClipboardItemControl.xaml 的交互逻辑
    /// </summary>
    public partial class ClipboardItemControl : UserControl
    {
        public static readonly DependencyProperty ClipboardItemProperty =
            DependencyProperty.Register("ClipboardItem", typeof(ClipboardItem), typeof(ClipboardItemControl), 
                new PropertyMetadata(null, OnClipboardItemChanged));

        public static readonly DependencyProperty IsSelectedProperty =
            DependencyProperty.Register("IsSelected", typeof(bool), typeof(ClipboardItemControl), 
                new PropertyMetadata(false, OnIsSelectedChanged));

        public static readonly DependencyProperty CopyCommandProperty =
            DependencyProperty.Register("CopyCommand", typeof(System.Windows.Input.ICommand), typeof(ClipboardItemControl));

        public static readonly DependencyProperty DeleteCommandProperty =
            DependencyProperty.Register("DeleteCommand", typeof(System.Windows.Input.ICommand), typeof(ClipboardItemControl));

        public ClipboardItem ClipboardItem
        {
            get { return (ClipboardItem)GetValue(ClipboardItemProperty); }
            set { SetValue(ClipboardItemProperty, value); }
        }

        public bool IsSelected
        {
            get { return (bool)GetValue(IsSelectedProperty); }
            set { SetValue(IsSelectedProperty, value); }
        }

        public System.Windows.Input.ICommand CopyCommand
        {
            get { return (System.Windows.Input.ICommand)GetValue(CopyCommandProperty); }
            set { SetValue(CopyCommandProperty, value); }
        }

        public System.Windows.Input.ICommand DeleteCommand
        {
            get { return (System.Windows.Input.ICommand)GetValue(DeleteCommandProperty); }
            set { SetValue(DeleteCommandProperty, value); }
        }

        public ClipboardItemControl()
        {
            InitializeComponent();
            
            // 设置按钮命令
            CopyButton.Click += (s, e) =>
            {
                if (CopyCommand != null && CopyCommand.CanExecute(ClipboardItem))
                {
                    CopyCommand.Execute(ClipboardItem);
                }
            };

            DeleteButton.Click += (s, e) =>
            {
                if (DeleteCommand != null && DeleteCommand.CanExecute(ClipboardItem))
                {
                    DeleteCommand.Execute(ClipboardItem);
                }
            };

            // 鼠标进入时显示删除按钮
            this.MouseEnter += (s, e) =>
            {
                DeleteButton.Visibility = Visibility.Visible;
            };

            // 鼠标离开时隐藏删除按钮
            this.MouseLeave += (s, e) =>
            {
                if (!IsSelected)
                {
                    DeleteButton.Visibility = Visibility.Collapsed;
                }
            };
        }

        private static void OnClipboardItemChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = d as ClipboardItemControl;
            if (control != null && e.NewValue is ClipboardItem item)
            {
                // 更新内容
                control.ContentText.Text = item.Content;
                
                // 更新时间
                var converter = new CopyboardManager.DateTimeToStringConverter();
                control.TimeText.Text = converter.Convert(item.CopiedTime, typeof(string), null, null) as string;

                // 更新图标
                control.UpdateIcon(item);
            }
        }

        private static void OnIsSelectedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = d as ClipboardItemControl;
            if (control != null)
            {
                bool isSelected = (bool)e.NewValue;
                
                // 更新选中状态样式
                if (isSelected)
                {
                    control.MainBorder.Background = (SolidColorBrush)Application.Current.Resources["PrimaryLightBrush"];
                    control.DeleteButton.Visibility = Visibility.Visible;
                }
                else
                {
                    control.MainBorder.Background = (SolidColorBrush)Application.Current.Resources["BackgroundBrush"];
                    control.DeleteButton.Visibility = Visibility.Collapsed;
                }
            }
        }

        private void UpdateIcon(ClipboardItem item)
        {
            switch (item.ContentType)
            {
                case ClipboardContentType.Text:
                    IconText.Text = "T";
                    break;
                case ClipboardContentType.Image:
                    IconText.Text = "I";
                    break;
                case ClipboardContentType.File:
                    IconText.Text = "F";
                    break;
                default:
                    IconText.Text = "?";
                    break;
            }
        }
    }
}