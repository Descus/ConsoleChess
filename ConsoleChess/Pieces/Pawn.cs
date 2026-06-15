namespace ConsoleChess.Pieces;

public class Pawn : Piece
{
    public Pawn(GridPos pos, PieceColor color) : base(pos, color, PieceType.Pawn) { }

    public override List<GridPos> PossibleMoves(Grid board)
    {
        int dir = Color == PieceColor.White ? 1 : -1;
        List<GridPos> moves = new();

        GridPos oneAhead = new(Pos.File, Pos.Rank + dir);
        if (board.IsInsideBoard(oneAhead) && board.IsEmpty(oneAhead.File, oneAhead.Rank))
        {
            moves.Add(oneAhead);

            if (Pos.Rank == StartPos.Rank)
            {
                GridPos twoAhead = new (Pos.File, Pos.Rank + 2 * dir);
                if (board.IsInsideBoard(twoAhead) && board.IsEmpty(twoAhead.File, twoAhead.Rank))
                    moves.Add(twoAhead);
            }
        }

        foreach (int df in new[] { -1, 1 })
        {
            GridPos diag = new (Pos.File + df, Pos.Rank + dir);
            if (!board.IsInsideBoard(diag)) continue;
            Piece? target = board.Get(diag.File, diag.Rank);
            if (target is not null && target.Color != Color)
                moves.Add(diag);
        }
        // (En passant not implemented)
        return moves;
    }

    protected override char Symbol => 'p';

    public override void Move(Grid board, GridPos to)
    {
        board.Remove(Pos);

        // Promotion (auto-promote to Queen on the last rank)
        bool promotes = to.Rank == 0 || to.Rank == board.Height;
        Piece result = promotes ? new Queen(to, Color) : WithPosition(to);
        board.SetAt(to, result);
    }
}