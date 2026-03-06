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
        private CircleCreator currentCircleCreator;
        private SquareCreator currentSquareCreator;
        private TriangleCreator currentTriangleCreator;

        public MainWindow()
        {
            InitializeComponent();
            UpdateCreators("Красный");
        }

        private void ColorComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ColorComboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                UpdateCreators(selectedItem.Content.ToString());
                ClearFigures();
            }
        }

        private void UpdateCreators(string color)
        {
            switch (color)
            {
                case "Красный":
                    currentCircleCreator = new RedCircleCreator();
                    currentSquareCreator = new RedSquareCreator();
                    currentTriangleCreator = new RedTriangleCreator();
                    break;
                case "Синий":
                    currentCircleCreator = new BlueCircleCreator();
                    currentSquareCreator = new BlueSquareCreator();
                    currentTriangleCreator = new BlueTriangleCreator();
                    break;
                case "Зелёный":
                    currentCircleCreator = new GreenCircleCreator();
                    currentSquareCreator = new GreenSquareCreator();
                    currentTriangleCreator = new GreenTriangleCreator();
                    break;
            }
        }

        private void ClearFigures()
        {
            FiguresPanel.Children.Clear();
        }

        private void AddCircleButton_Click(object sender, RoutedEventArgs e)
        {
            if (currentCircleCreator != null)
            {
                var circle = currentCircleCreator.CreateCircle();
                FiguresPanel.Children.Add(circle.CreateUIElement());
            }
        }

        private void AddSquareButton_Click(object sender, RoutedEventArgs e)
        {
            if (currentSquareCreator != null)
            {
                var square = currentSquareCreator.CreateSquare();
                FiguresPanel.Children.Add(square.CreateUIElement());
            }
        }

        private void AddTriangleButton_Click(object sender, RoutedEventArgs e)
        {
            if (currentTriangleCreator != null)
            {
                var triangle = currentTriangleCreator.CreateTriangle();
                FiguresPanel.Children.Add(triangle.CreateUIElement());
            }
        }
    }
}
