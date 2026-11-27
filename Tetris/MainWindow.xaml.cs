using System.Windows;
using Tetris.Logic;

namespace Tetris;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        var board = new Board();
        int[,] test =
{
    { 0,0,0,0,0,0,0,0,0,0 }, // 0
    { 0,0,0,0,0,0,0,0,0,0 }, // 1
    { 0,0,0,0,0,0,0,0,0,0 }, // 2
    { 0,0,0,0,0,0,0,0,0,0 }, // 3
    { 0,0,0,0,0,0,0,0,0,0 }, // 4
    { 0,0,0,0,0,0,0,0,0,0 }, // 5
    { 0,0,0,0,0,0,0,0,0,0 }, // 6
    { 0,0,0,0,0,0,0,0,0,0 }, // 7
    { 0,0,0,0,0,0,0,0,0,0 }, // 8
    { 0,0,0,0,0,0,0,0,0,0 }, // 9
    { 0,0,0,0,0,0,0,0,0,0 }, // 10
    { 0,0,0,0,0,0,0,0,0,0 }, // 11
    { 0,0,0,0,0,0,0,0,0,0 }, // 12
    { 0,0,0,0,0,0,0,0,0,0 }, // 13
    { 0,0,0,0,0,0,0,0,0,0 }, // 14
    { 0,0,0,0,0,0,0,0,0,0 }, // 15
    { 0,0,0,0,0,0,0,0,0,0 }, // 16
    { 0,0,0,5,0,0,0,0,0,0 }, // 17
    { 1,1,1,1,1,1,1,1,1,1  }, // 18
    { 1,1,1,1,1,1,1,1,1,1 }, // 19
};
        Array.Copy(test, board.Field, test.Length);

        board.ClearFullRows();

        // Assert
        System.Diagnostics.Debug.WriteLine($"Field[19,3]: {board.Field[19, 3]}");
        System.Diagnostics.Debug.WriteLine($"Field[17,3]: {board.Field[17, 3]}");
        System.Diagnostics.Debug.WriteLine($"IsRowFull(18): {board.IsRowFull(18)}");
    }
}