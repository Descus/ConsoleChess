using System.Reflection.Metadata.Ecma335;
using ConsoleChess.Pieces;

namespace ConsoleChess;

public class Grid
{
    private List<List<Piece?>> Positions { get; }

    public int Width { get; }
    public int Height { get; }

    public GridPos WhiteKing { get; private set; }
    public GridPos BlackKing { get; private set; }
    
    public Grid(int width, int height)
    {
        Width = width;
        Height = height;
        Positions = [];
        for (int f = 0; f < Width; f++)
        {
            var column = new List<Piece?>();
            for (int r = 0; r < Height; r++)
                column.Add(null);
            Positions.Add(column);
        }
    }
    

    public Grid(List<List<Piece?>> positions)
    {
        Positions = positions;
        Width = positions.Count;
    }
    
    public void Set(Piece piece)
    {
        if(piece.Pos.File < 0 || piece.Pos.File >= Width || piece.Pos.Rank < 0 || piece.Pos.Rank >= Height) return;
        Positions[piece.Pos.File][piece.Pos.Rank] = piece;
    }

    public void SetAt(GridPos pos, Piece? piece)
    {
        if (pos.File < 0 || pos.File >= Width || pos.Rank < 0 || pos.Rank >= Height) return;
        Positions[pos.File][pos.Rank] = piece;
    }

    public void Remove(GridPos pos)
    {
        Positions[pos.File][pos.Rank] = null;
    }

    public Piece? Get(int x, int y) => Positions[x][y];
    public Piece? Get(GridPos pos) => Get(pos.File, pos.Rank);
    
    public bool IsEmpty(int x, int y) => Get(x, y) is null;
    
    public bool IsInsideBoard(GridPos pos) => pos.File >= 0 && pos.File < Width && pos.Rank >= 0 && pos.Rank < Height;

    public void Render()
    {
        
    }

}