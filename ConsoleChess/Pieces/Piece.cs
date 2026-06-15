namespace ConsoleChess.Pieces;

public abstract class Piece
{
    public PieceColor Color { get; init; }
    public PieceType Type { get; init; }
    
    public GridPos Pos { get; init; }

    public GridPos StartPos { get; init; }

    public bool IsEmpty => Type == PieceType.None;

    protected Piece(GridPos pos, PieceColor color, PieceType type)
    {
        Pos = pos;
        StartPos = pos;
        Color = color;
        Type = type;
    }
    
    public abstract List<GridPos> PossibleMoves(Grid board);

    /// <summary>Executes this piece's move on the board.</summary>
    public virtual void Move(Grid board, GridPos to)
    {
        board.Remove(Pos);
        board.SetAt(to, WithPosition(to));
    }

    public Piece WithPosition(GridPos newPos) => Type switch
    {
        PieceType.Pawn => new Pawn(newPos, Color),
        PieceType.Knight => new Knight(newPos, Color),
        PieceType.Bishop => new Bishop(newPos, Color),
        PieceType.Rook => new Rook(newPos, Color),
        PieceType.Queen => new Queen(newPos, Color),
        PieceType.King => new King(newPos, Color),
        _ => throw new ArgumentOutOfRangeException()
    };

    /// <summary>The character used to render this piece (always lowercase).</summary>
    protected abstract char Symbol { get; }

    /// <summary>Renders this piece's glyph with the given background colour.</summary>
    public string RenderCell(string bgColor)
    {
        string fgMarkup = Color == PieceColor.White ? "bold white" : "bold rgb(20,20,20)";
        return $"[{fgMarkup} on {bgColor}]{Glyph()}[/]";
    }

    private string Glyph()
    {
        string s = Symbol.ToString();
        return s.ToUpper();
    }
}