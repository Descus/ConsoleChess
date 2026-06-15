namespace ConsoleChess.Pieces;

public class Knight : Piece
{
    
    private readonly GridPos[] _offsets =  [(1, 2), (2, 1), (2, -1), (1, -2), (-1, -2), (-2, -1), (-2, 1), (-1, 2) ];
    public Knight(GridPos pos, PieceColor color) : base(pos, color, PieceType.Knight)
    {
    }

    public override List<GridPos> PossibleMoves(Grid board)
    {
        List<GridPos> moves = [];
        foreach (GridPos dir in _offsets)
        {
            GridPos to = Pos + dir;
            if (!board.IsInsideBoard(to)) continue;
            var target = board.Get(to);
            if (target is null || target.Color != Color)
                moves.Add(to);
        }
        return moves;
    }

    protected override char Symbol => 'n';
}