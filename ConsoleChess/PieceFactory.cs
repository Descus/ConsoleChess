namespace ConsoleChess.Pieces;

public static class PieceFactory
{
    public static Piece Create(PieceType type, GridPos pos, PieceColor color) => type switch
    {
        PieceType.Pawn => new Pawn(pos, color),
        PieceType.Knight => new Knight(pos, color),
        PieceType.Bishop => new Bishop(pos, color),
        PieceType.Rook => new Rook(pos, color),
        PieceType.Queen => new Queen(pos, color),
        PieceType.King => new King(pos, color),
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
    };
}
