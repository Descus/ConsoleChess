namespace ConsoleChess.Pieces;

public class King: Piece
{
    public King(GridPos pos, PieceColor color) : base(pos, color, PieceType.King) { }

    public override List<GridPos> PossibleMoves(Grid board)
    {
        List<GridPos> moves = new();
        for (int df = -1; df <= 1; df++)
        {
            for (int dr = -1; dr <= 1; dr++)
            {
                if (df == 0 && dr == 0) continue; 
                GridPos to = (Pos.File + df, Pos.Rank + dr);
                if (!board.IsInsideBoard(to)) continue;
                Piece? target = board.Get(to.File, to.Rank);
                if (target is null || target.Color != Color)
                    moves.Add(to);
            }
        }
        return moves;
    }
    
    protected override char Symbol => 'k';
}