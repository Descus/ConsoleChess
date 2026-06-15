namespace ConsoleChess;

public struct GridPos
{
    public GridPos(int file, int rank)
    {
        File = file;
        Rank = rank;
    }
    
    public int File { get; }
    public int Rank { get; }
    
    public static GridPos operator+ (GridPos a, GridPos b) => new (a.File + b.File, a.Rank + b.Rank);
    
    public static implicit operator GridPos((int a, int b) tuple) => new (tuple.a, tuple.b);
    public static implicit operator (int a, int b) (GridPos pos) => (pos.File, pos.Rank);
}