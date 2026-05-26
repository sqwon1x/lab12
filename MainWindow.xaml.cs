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
using System.IO;

namespace lab12
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnDraw_Click(object sender, RoutedEventArgs e)
        {
            MyCanvas.Children.Clear();

            double centerX = 175;
            double centerY = 175;

            Ellipse sclera = new Ellipse
            {
                Width = 200,
                Height = 200,
                Fill = Brushes.White,
                Stroke = Brushes.Black,
                StrokeThickness = 2
            };
            Canvas.SetLeft(sclera, centerX - 100);
            Canvas.SetTop(sclera, centerY - 100);
            MyCanvas.Children.Add(sclera);

            Ellipse iris = new Ellipse
            {
                Width = 110,
                Height = 110,
                Fill = Brushes.DeepSkyBlue,
                Stroke = Brushes.DodgerBlue,
                StrokeThickness = 1
            };
            Canvas.SetLeft(iris, centerX - 55);
            Canvas.SetTop(iris, centerY - 55);
            MyCanvas.Children.Add(iris);

            Ellipse pupil = new Ellipse
            {
                Width = 50,
                Height = 50,
                Fill = Brushes.Black
            };
            Canvas.SetLeft(pupil, centerX - 25);
            Canvas.SetTop(pupil, centerY - 25);
            MyCanvas.Children.Add(pupil);

            Ellipse blink = new Ellipse
            {
                Width = 12,
                Height = 12,
                Fill = Brushes.White
            };
            Canvas.SetLeft(blink, centerX - 12);
            Canvas.SetTop(blink, centerY - 12);
            MyCanvas.Children.Add(blink);
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (MyCanvas.Children.Count == 0)
            {
                MessageBox.Show("Спочатку намалюйте око!");
                return;
            }

            try
            {
                RenderTargetBitmap rtb = new RenderTargetBitmap((int)MyCanvas.Width, (int)MyCanvas.Height, 96d, 96d, PixelFormats.Pbgra32);

                rtb.Render(MyCanvas);

                PngBitmapEncoder encoder = new PngBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(rtb));

                string filePath = "eye.png";

                using (FileStream fs = new FileStream(filePath, FileMode.Create))
                {
                    encoder.Save(fs);
                }

                MessageBox.Show($"Зображення збережено як {filePath}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка при збереженні зображення: {ex.Message}");
            }
        }
    }
}