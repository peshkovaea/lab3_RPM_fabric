using lab3_RPM.FactoryMethodWPF;
using System;
using System.Collections.Generic;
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

namespace lab3_RPM
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private IFigureFactory currentFactory;

        public MainWindow()
        {
            InitializeComponent();
            UpdateFactory("Красный");
        }

        private void ColorComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ColorComboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                UpdateFactory(selectedItem.Content.ToString());
                ClearFigures();
            }
        }

        private void UpdateFactory(string color)
        {
            switch (color)
            {
                case "Красный":
                    currentFactory = new RedFactory();
                    break;
                case "Синий":
                    currentFactory = new BlueFactory();
                    break;
                case "Зелёный":
                    currentFactory = new GreenFactory();
                    break;
            }
        }

        private void ClearFigures()
        {
            FiguresPanel.Children.Clear();
        }

        private void AddCircleButton_Click(object sender, RoutedEventArgs e)
        {
            if (currentFactory != null)
            {
                var circle = currentFactory.CreateCircle();
                FiguresPanel.Children.Add(circle.CreateUIElement());
            }
        }

        private void AddSquareButton_Click(object sender, RoutedEventArgs e)
        {
            if (currentFactory != null)
            {
                var square = currentFactory.CreateSquare();
                FiguresPanel.Children.Add(square.CreateUIElement());
            }
        }

        private void AddTriangleButton_Click(object sender, RoutedEventArgs e)
        {
            if (currentFactory != null)
            {
                var triangle = currentFactory.CreateTriangle();
                FiguresPanel.Children.Add(triangle.CreateUIElement());
            }
        }
    }
}
