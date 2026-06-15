namespace ConsoleChess;

public abstract class Piece
{
    public PieceColor Color { get; init; }
    public PieceType Type { get; init; }
    
    protected GridPos Pos;

    protected GridPos StartPos;

    public bool IsEmpty => Type == PieceType.None;

    protected Piece(GridPos pos, PieceColor color, PieceType type)
    {
        Pos = pos;
        StartPos = pos;
        Color = color;
        Type = type;
    }
    
    protected abstract List<GridPos> PossibleMoves(Grid board);

    protected abstract void Move(GridPos to);

    public string Symbol()
    {
        if (IsEmpty) return " ";
        char c = Type switch
        {
            PieceType.Pawn => 'p',
            PieceType.Knight => 'n',
            PieceType.Bishop => 'b',
            PieceType.Rook => 'r',
            PieceType.Queen => 'q',
            PieceType.King => 'k',
            _ => ' '
        };
        return Color == PieceColor.White ? c.ToString().ToUpper() : c.ToString();
    }
}