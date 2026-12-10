using System.Diagnostics;
using System.Windows;
using Tetris.Logic;

namespace Tetris;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        var game = new Game();
        for (int i = 0; i < 10; i++)
        {
            game.Move(-1);
        }

        // Фигура стартует в строке 0, до дна максимум ~19 шагов.
        // 25 тиков хватит, чтобы первая точно зафиксировалась.
        for (int t = 0; t < 25; t++)
        {
            game.Tick();
        }

        // Рисуем поле: '.' пусто, цифра = ColorId
        for (int r = 0; r < game.Board.Field.GetLength(0); r++)
        {
            string line = "";
            for (int c = 0; c < game.Board.Field.GetLength(1); c++)
            {
                int v = game.Board.Field[r, c];
                line += v == 0 ? "." : v.ToString();
            }
            Debug.WriteLine($"{r,2}: {line}");
        }
        Debug.WriteLine($"IsGameOver: {game.IsGameOver}");
    }
}