using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace BookCrossing.Helpers
{

    public static class PasswordBoxBehavior
    {
        public static readonly DependencyProperty BoundPasswordProperty =
            DependencyProperty.RegisterAttached(
                "BoundPassword",
                typeof(string),
                typeof(PasswordBoxBehavior),
                new FrameworkPropertyMetadata(
                    null,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    OnBoundPasswordChanged));

        private static readonly DependencyProperty HandlerAttachedProperty =
            DependencyProperty.RegisterAttached(
                "HandlerAttached", typeof(bool), typeof(PasswordBoxBehavior),
                new PropertyMetadata(false));

        private static readonly DependencyProperty UpdatingPasswordProperty =
            DependencyProperty.RegisterAttached(
                "UpdatingPassword", typeof(bool), typeof(PasswordBoxBehavior),
                new PropertyMetadata(false));

        public static string GetBoundPassword(DependencyObject obj) =>
            (string?)obj.GetValue(BoundPasswordProperty) ?? string.Empty;

        public static void SetBoundPassword(DependencyObject obj, string value) =>
            obj.SetValue(BoundPasswordProperty, value);

        private static bool GetHandlerAttached(DependencyObject obj) =>
            (bool)obj.GetValue(HandlerAttachedProperty);

        private static void SetHandlerAttached(DependencyObject obj, bool value) =>
            obj.SetValue(HandlerAttachedProperty, value);

        private static bool GetUpdatingPassword(DependencyObject obj) =>
            (bool)obj.GetValue(UpdatingPasswordProperty);

        private static void SetUpdatingPassword(DependencyObject obj, bool value) =>
            obj.SetValue(UpdatingPasswordProperty, value);

        private static void OnBoundPasswordChanged(
            DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
        {
            if (dependencyObject is not PasswordBox passwordBox)
                return;

            if (!GetHandlerAttached(passwordBox))
            {
                passwordBox.PasswordChanged += PasswordBox_PasswordChanged;
                SetHandlerAttached(passwordBox, true);
            }

            if (GetUpdatingPassword(passwordBox))
                return;

            string value = e.NewValue?.ToString() ?? string.Empty;
            if (passwordBox.Password != value)
                passwordBox.Password = value;
        }

        private static void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (sender is not PasswordBox passwordBox || GetUpdatingPassword(passwordBox))
                return;

            try
            {
                SetUpdatingPassword(passwordBox, true);

                passwordBox.SetCurrentValue(BoundPasswordProperty, passwordBox.Password);
                passwordBox.GetBindingExpression(BoundPasswordProperty)?.UpdateSource();
            }
            finally
            {
                SetUpdatingPassword(passwordBox, false);
            }
        }
    }
}
