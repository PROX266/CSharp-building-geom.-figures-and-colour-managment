using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        FrameworkElement selectedElement = null;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Element_Click(object sender, MouseButtonEventArgs e)
        {
            selectedElement = (FrameworkElement)sender;
            this.Title = "Выбран: " + selectedElement.Name;

            UpdateStrokeLabel();
        }

        private void Color_Left(object Sender, MouseButtonEventArgs e)
        {
            if (selectedElement == null) return;
            Brush newColor = ((Button)Sender).Background;

            if (selectedElement is Shape shape)
            {
                if (shape.Stroke.ToString() == newColor.ToString()) return;
                shape.Fill = newColor;
            }
            else if (selectedElement is Border border)
            {
                if (border.BorderBrush.ToString() == newColor.ToString()) return;
                border.Background = newColor;
            }
        }

        private void Color_Right(object Sender, MouseButtonEventArgs e)
        {
            if (selectedElement == null) return;
            Brush newColor = ((Button)Sender).Background;

            if (selectedElement is Shape shape)
            {
                if (shape.Fill.ToString() == newColor.ToString()) return;
                shape.Stroke = newColor;
            }
            else if (selectedElement is Border border)
            {
                if (border.Background.ToString() == newColor.ToString()) return;
                border.BorderBrush = newColor;
            }
        }

        private void Stroke_Increase(object sender, RoutedEventArgs e) => ChangeThickness(1);
        private void Stroke_Decrease(object sender, RoutedEventArgs e) => ChangeThickness(-1);

        private void ChangeThickness(double step)
        {
            if (selectedElement == null) return;

            if (selectedElement is Shape shape)
            {
                double val = shape.StrokeThickness + step;
                if (val >= 1 && val <= 20) shape.StrokeThickness = val;
            }
            else if (selectedElement is Border border)
            {
                double val = border.BorderThickness.Left + step;
                if (val >= 1 && val <= 20) border.BorderThickness = new Thickness(val);
            }
            UpdateStrokeLabel();
        }

        private void UpdateStrokeLabel()
        {
            if (selectedElement is Shape shape) StrokeText.Text = shape.StrokeThickness.ToString();
            else if (selectedElement is Border border) StrokeText.Text = border.BorderThickness.Left.ToString();
        }
    }
}