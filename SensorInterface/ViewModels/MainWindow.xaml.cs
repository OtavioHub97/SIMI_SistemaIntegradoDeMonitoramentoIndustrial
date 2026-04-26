using System;
using System.Windows;

namespace SensorInterface
{
    /// <summary>
    /// Lógica de interação para MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            
            InitializeComponent();

            this.DataContext = new MainViewModel();
        }
    }
}