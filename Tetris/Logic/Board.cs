namespace Tetris.Logic;

public class Board
{
    public int[,] Field { get; private set; } = new int[20, 10];

    public bool IsInside(int y, int x)
    {
        if (y < 0 || y > Field.GetLength(0) - 1) return false;
        if (x < 0 || x > Field.GetLength(1) - 1) return false;
        return true;
    }

    public bool IsEmpty(int y, int x)
    {
        return Field[y, x] == 0;
    }

    public bool IsRowFull(int y)
    {
        for (int c = 0; c < Field.GetLength(1); c++)
        {
            if (Field[y, c] == 0)
            {
                return false;
            }
        }
        return true;
    }

    public void RemoveRow(int y)
    {
        for (int i = y; i >= 0; i--)
        {
            if (i == 0)
            {
                for (int c = 0; c < Field.GetLength(1); c++)
                {
                    Field[i, c] = 0;
                }
            }
            else
            {
                for (int c = 0; c < Field.GetLength(1); c++)
                {
                    Field[i, c] = Field[i - 1, c];
                }
            }
        }
    }

    public void ClearFullRows()
    {
        for (int r = 0; r < Field.GetLength(0); r++)
        {
            if (IsRowFull(r))
            {
                RemoveRow(r);
            }
        }
    }
}