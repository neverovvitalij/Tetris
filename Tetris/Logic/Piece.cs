namespace Tetris.Logic;

public class Piece
{
    public int Size { get; private set; }
    public int[,] Cells { get; private set; }
    public int ColorId {  get; private set; }

    public Piece(int size, int[,] cells, int colorId)
    {
        this.Size = size;
        this.Cells = cells;
        this.ColorId = colorId;
    }

    public int[,] GetRotatedCells()
    {
        int[,] result = new int[Cells.GetLength(0),Cells.GetLength(1)];
        for (int i = 0; i < Cells.GetLength(0); i++)
        {
            result[i , 0] = Cells[i, 1];
            result[i , 1] = Size - 1 - Cells[i, 0];
        }
        return result;
    }

    public void ApplyRotation(int[,] newCells)
    {
        Array.Copy(newCells, Cells, newCells.Length);
    }
}
