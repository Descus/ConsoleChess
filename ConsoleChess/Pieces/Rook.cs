namespace ConsoleChess.Pieces;

public class Rook: Piece
{
    private readonly GridPos[] _directions = [(-1, 0), (1, 0), (0, -1), (0, 1)];
    public Rook(GridPos pos, PieceColor color) : base(pos, color, PieceType.Rook)
    {
    }

    public override List<GridPos> PossibleMoves(Grid board)
    {
        List<GridPos> moves = new();
        foreach (GridPos dir in _directions)
        {
            GridPos diag = Pos + dir;
            while (board.IsInsideBoard(diag))
            {
                Piece? target = board.Get(diag);
                if (target is null)
                {
                    moves.Add(diag);
                }
                else
                {
                    if (target.Color != Color)
                        moves.Add(diag);
                    break;
                }
                diag += dir;
            }
        }
        return moves;
    }
    protected override char Symbol => 'r';
}