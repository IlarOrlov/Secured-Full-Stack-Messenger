using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WixardWPF
{
    /// <summary>
    /// Interaction logic for LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        private const int SQUARE_SIZE = 50;
        private const int SQUARE_SPACING = 3;

        private int gridWidth;
        private int gridHeight;

        private readonly Rectangle[,] squares;
        private readonly Color DefaultColor = (Color)ColorConverter.ConvertFromString("#362a38");
        private readonly Color HoverColor = (Color)ColorConverter.ConvertFromString("#9141a2");
        private readonly Dictionary<Rectangle, DateTime> lastHovered = new();
        private readonly System.Timers.Timer fadeOutTimer;
        private readonly double trailDuration = 0.3;

        public LoginPage()
        {
            InitializeComponent();
            CalculateGridSize();

            squares = new Rectangle[gridWidth, gridHeight];
            CreateGrid();
            MainCanvas.MouseMove += Canvas_MouseMove;

            fadeOutTimer = new System.Timers.Timer(100);
            fadeOutTimer.Elapsed += FadeOutSquares;
            fadeOutTimer.Start();
        }

        private void CalculateGridSize()
        {
            double screenWidth = SystemParameters.PrimaryScreenWidth;
            double screenHeight = SystemParameters.PrimaryScreenHeight;

            gridWidth = (int)(screenWidth / (SQUARE_SIZE + SQUARE_SPACING));
            gridHeight = (int)(screenHeight / (SQUARE_SIZE + SQUARE_SPACING));

            MainCanvas.Width = screenWidth;
            MainCanvas.Height = screenHeight;
        }

        private void CreateGrid()
        {
            for (int x = 0; x < gridWidth; x++)
            {
                for (int y = 0; y < gridHeight; y++)
                {
                    var rect = new Rectangle
                    {
                        Width = SQUARE_SIZE,
                        Height = SQUARE_SIZE,
                        Fill = new SolidColorBrush(DefaultColor),
                        Opacity = 1,
                    };
                    double posX = x * (SQUARE_SIZE + SQUARE_SPACING);
                    double posY = y * (SQUARE_SIZE + SQUARE_SPACING);

                    Canvas.SetLeft(rect, posX);
                    Canvas.SetTop(rect, posY);

                    MainCanvas.Children.Add(rect);
                    squares[x, y] = rect;
                }
            }
        }

        private void Canvas_MouseMove(object sender, MouseEventArgs e)
        {
            var position = e.GetPosition(MainCanvas);

            double x = Math.Floor(position.X / (SQUARE_SIZE + SQUARE_SPACING)) * (SQUARE_SIZE + SQUARE_SPACING);
            double y = Math.Floor(position.Y / (SQUARE_SIZE + SQUARE_SPACING)) * (SQUARE_SIZE + SQUARE_SPACING);

            int gridX = (int)(x / (SQUARE_SIZE + SQUARE_SPACING));
            int gridY = (int)(y / (SQUARE_SIZE + SQUARE_SPACING));

            if (gridX >= 0 && gridX < gridWidth && gridY >= 0 && gridY < gridHeight)
            {
                var square = squares[gridX, gridY];
                AnimateSquare(square, true);
                lastHovered[square] = DateTime.Now;
            }
        }

        private void FadeOutSquares(object sender, ElapsedEventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                var now = DateTime.Now;
                foreach (var square in new List<Rectangle>(lastHovered.Keys))
                {
                    if ((now - lastHovered[square]).TotalSeconds > trailDuration)
                    {
                        AnimateSquare(square, false);
                        lastHovered.Remove(square);
                    }
                }
            });
        }

        private void AnimateSquare(Rectangle square, bool fadeIn)
        {
            var colorAnimation = new ColorAnimation
            {
                To = fadeIn ? HoverColor : DefaultColor,
                Duration = new Duration(TimeSpan.FromSeconds(fadeIn ? 0.2 : 1)),
            };
            (square.Fill as SolidColorBrush).BeginAnimation(SolidColorBrush.ColorProperty, colorAnimation);
        }
    }
}
