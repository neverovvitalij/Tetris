namespace Tetris.Logic;

public class Game
{
    private Random _random = new Random();
    private int _row;
    private int _col;
    public Board Board { get; private set; } = new Board();
    private Piece[] _templates =
        [
        new Piece(4, new int[,] { {1,0}, {1,1}, {1,2}, {1,3} }, 1), // I
        new Piece(2, new int[,] { {0,0}, {0,1}, {1,0}, {1,1} }, 2), // O
        new Piece(3, new int[,] { {0,1}, {1,0}, {1,1}, {1,2} }, 3), // T
        new Piece(3, new int[,] { {0,1}, {0,2}, {1,0}, {1,1} }, 4), // S
        new Piece(3, new int[,] { {0,0}, {0,1}, {1,1}, {1,2} }, 5), // Z
        new Piece(3, new int[,] { {0,0}, {1,0}, {1,1}, {1,2} }, 6), // J
        new Piece(3, new int[,] { {0,2}, {1,0}, {1,1}, {1,2} }, 7), // L
        ];
    private Piece _currentPiece;
    public bool IsGameOver { get; private set; }

    public Game() => SpawnPiece();

    private void SpawnPiece()
    {
        var randomIndex = _random.Next(0, _templates.Length);
        _currentPiece = new Piece(_templates[randomIndex].Size, _templates[randomIndex].Cells, _templates[randomIndex].ColorId);
        _row = 0;
        _col = _random.Next(0, 7);

        if (!CanPlace(_currentPiece.Cells)) IsGameOver = true;
    }

    private bool CanPlace(int[,] cells, int dRow = 0, int dCol = 0)
    {
        for (int y = 0; y < cells.GetLength(0); y++)
        {
            var fieldRow = cells[y, 0] + _row + dRow;
            var fieldCol = cells[y, 1] + _col + dCol;

            if (!Board.IsInside(fieldRow, fieldCol)) return false;
            if (!Board.IsEmpty(fieldRow, fieldCol)) return false;
        }
        return true;
    }

    public void Tick()
    {
        if (IsGameOver) return;

        bool canPlaceOrNote = CanPlace(_currentPiece.Cells, 1);
        if (canPlaceOrNote)
        {
            ++_row;
        }
        else
        {
            for (int i = 0; i < _currentPiece.Cells.GetLength(0); i++)
            {
                var fieldRow = _currentPiece.Cells[i, 0] + _row;
                var fieldCol = _currentPiece.Cells[i, 1] + _col;
                Board.Field[fieldRow, fieldCol] = _currentPiece.ColorId;
            }
            Board.ClearFullRows();
            SpawnPiece();
        }
    }

    public void Move(int dCol)
    {
        if(IsGameOver) return;

        bool canPlaceOrNote = CanPlace(_currentPiece.Cells, dCol: dCol);

        if (canPlaceOrNote) _col += dCol;
    }

    public void Rotate()
    {
        if (IsGameOver) return;

        var rotatedCells = _currentPiece.GetRotatedCells();

        bool canPlaceOrNote = CanPlace(rotatedCells);

        if (canPlaceOrNote)
        {
            _currentPiece.ApplyRotation(rotatedCells);
        }
    }
}
