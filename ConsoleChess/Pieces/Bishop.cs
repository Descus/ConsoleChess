namespace ConsoleChess.Pieces;

public class Bishop: Piece
{
    private readonly GridPos[] _directions = [(-1, 1), (1, 1), (1, -1), (-1, -1)];
    
    public Bishop(GridPos pos, PieceColor color) : base(pos, color, PieceType.Bishop)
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
    
    protected override char Symbol => 'b';
}