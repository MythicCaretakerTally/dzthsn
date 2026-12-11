// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
﻿using System.Windows;
using AerodromeSniper.ViewModels;

namespace AerodromeSniper;

public partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }

    protected override void OnStateChanged(EventArgs e)
    {
        base.OnStateChanged(e);
        // ugly but works: chromeless window hides its resize border when
        // maximized, 6px padding puts the content back inside the screen
        RootBorder.Padding = WindowState == WindowState.Maximized ? new Thickness(6) : new Thickness(0);
    }

    private void OnMinimize(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;

    private void OnToggleMaximize(object sender, RoutedEventArgs e) =>
        WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;

    private void OnCloseClick(object sender, RoutedEventArgs e) => Close();
}
