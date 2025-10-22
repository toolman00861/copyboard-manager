using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace CopyboardManager.Controls
{
    /// <summary>
    /// AnimatedButton.xaml 的交互逻辑
    /// </summary>
    public partial class AnimatedButton : UserControl
    {
        // 依赖属性
        public static readonly DependencyProperty CommandProperty =
            DependencyProperty.Register("Command", typeof(ICommand), typeof(AnimatedButton));

        public static readonly DependencyProperty CommandParameterProperty =
            DependencyProperty.Register("CommandParameter", typeof(object), typeof(AnimatedButton));

        public static readonly DependencyProperty ContentProperty =
            DependencyProperty.Register("Content", typeof(object), typeof(AnimatedButton), 
                new PropertyMetadata(null, OnContentChanged));

        public static readonly DependencyProperty BackgroundProperty =
            DependencyProperty.Register("Background", typeof(Brush), typeof(AnimatedButton), 
                new PropertyMetadata(Brushes.Transparent));

        public static readonly DependencyProperty BorderBrushProperty =
            DependencyProperty.Register("BorderBrush", typeof(Brush), typeof(AnimatedButton), 
                new PropertyMetadata(Brushes.Transparent));

        public static readonly DependencyProperty BorderThicknessProperty =
            DependencyProperty.Register("BorderThickness", typeof(Thickness), typeof(AnimatedButton), 
                new PropertyMetadata(new Thickness(0)));

        public static readonly DependencyProperty PaddingProperty =
            DependencyProperty.Register("Padding", typeof(Thickness), typeof(AnimatedButton), 
                new PropertyMetadata(new Thickness(10, 5, 10, 5)));

        // 事件
        public event RoutedEventHandler Click;

        // 属性
        public ICommand Command
        {
            get { return (ICommand)GetValue(CommandProperty); }
            set { SetValue(CommandProperty, value); }
        }

        public object CommandParameter
        {
            get { return GetValue(CommandParameterProperty); }
            set { SetValue(CommandParameterProperty, value); }
        }

        public new object Content
        {
            get { return GetValue(ContentProperty); }
            set { SetValue(ContentProperty, value); }
        }

        public new Brush Background
        {
            get { return (Brush)GetValue(BackgroundProperty); }
            set { SetValue(BackgroundProperty, value); }
        }

        public new Brush BorderBrush
        {
            get { return (Brush)GetValue(BorderBrushProperty); }
            set { SetValue(BorderBrushProperty, value); }
        }

        public new Thickness BorderThickness
        {
            get { return (Thickness)GetValue(BorderThicknessProperty); }
            set { SetValue(BorderThicknessProperty, value); }
        }

        public new Thickness Padding
        {
            get { return (Thickness)GetValue(PaddingProperty); }
            set { SetValue(PaddingProperty, value); }
        }

        // 动画
        private Storyboard _mouseOverAnimation;
        private Storyboard _mouseLeaveAnimation;
        private Storyboard _mouseDownAnimation;
        private Storyboard _mouseUpAnimation;

        public AnimatedButton()
        {
            InitializeComponent();
            
            // 获取动画
            _mouseOverAnimation = (Storyboard)FindResource("MouseOverAnimation");
            _mouseLeaveAnimation = (Storyboard)FindResource("MouseLeaveAnimation");
            _mouseDownAnimation = (Storyboard)FindResource("MouseDownAnimation");
            _mouseUpAnimation = (Storyboard)FindResource("MouseUpAnimation");
            
            // 设置事件处理
            MainBorder.MouseEnter += (s, e) => _mouseOverAnimation.Begin();
            MainBorder.MouseLeave += (s, e) => _mouseLeaveAnimation.Begin();
            MainBorder.MouseDown += (s, e) => _mouseDownAnimation.Begin();
            MainBorder.MouseUp += (s, e) => _mouseUpAnimation.Begin();
            
            // 点击事件
            MainBorder.MouseLeftButtonUp += (s, e) =>
            {
                Click?.Invoke(this, new RoutedEventArgs());
                
                if (Command != null && Command.CanExecute(CommandParameter))
                {
                    Command.Execute(CommandParameter);
                }
            };
            
            // 设置数据上下文
            DataContext = this;
        }

        private static void OnContentChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var button = d as AnimatedButton;
            if (button != null)
            {
                button.ContentPresenter.Content = e.NewValue;
            }
        }
    }
}