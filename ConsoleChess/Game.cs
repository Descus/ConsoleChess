using ConsoleChess.Pieces;
using Spectre.Console;

namespace ConsoleChess;

class Game
{
    public const int BoardSize = 8;

    Grid _board = new(BoardSize, BoardSize); // [file, rank] file=0..7 (a-h), rank=0..7 (1-8)
    PieceColor turn = PieceColor.White;
    string? statusMessage = null;

    // cursor position currently highlighted (file, rank)
    int cursorFile = 0;
    int cursorRank = 1;

    // currently selected piece to move from, null if nothing selected
    GridPos? selected = null;
    List<GridPos> legalMovesForSelected = new();

    bool gameOver = false;

    public Game()
    {
        SetupBoard();
    }

    private void SetupBoard()
    {
        PieceType[] backRank =
        [
            PieceType.Rook, PieceType.Knight, PieceType.Bishop, PieceType.Queen,
            PieceType.King, PieceType.Bishop, PieceType.Knight, PieceType.Rook
        ];

        for (int f = 0; f < BoardSize; f++)
        {
            _board.Set(new Pawn((f, 1), PieceColor.White));
            _board.Set(new Pawn((f, BoardSize - 2), PieceColor.Black));
            switch (backRank[f])
            {
                case PieceType.Knight:
                    _board.Set(new Knight((f, 0), PieceColor.White));
                    _board.Set(new Knight((f, BoardSize - 1), PieceColor.Black));
                    break;
                case PieceType.Bishop:
                    _board.Set(new Bishop((f, 0), PieceColor.White));
                    _board.Set(new Bishop((f, BoardSize - 1), PieceColor.Black));
                    break;
                case PieceType.Rook:
                    _board.Set(new Rook((f, 0), PieceColor.White));
                    _board.Set(new Rook((f, BoardSize - 1), PieceColor.Black));
                    break;
                case PieceType.Queen:
                    _board.Set(new Queen((f, 0), PieceColor.White));
                    _board.Set(new Queen((f, BoardSize - 1), PieceColor.Black));
                    break;
                case PieceType.King:
                    _board.Set(new King((f, 0), PieceColor.White));
                    _board.Set(new King((f, BoardSize - 1), PieceColor.Black));
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }

    public void Run()
    {
        while (true)
        {
            Render();

            var key = Console.ReadKey(true).Key;

            switch (key)
            {
                case ConsoleKey.LeftArrow:
                    cursorFile = Math.Max(0, cursorFile - 1);
                    break;
                case ConsoleKey.RightArrow:
                    cursorFile = Math.Min(BoardSize - 1, cursorFile + 1);
                    break;
                case ConsoleKey.UpArrow:
                    cursorRank = Math.Min(BoardSize - 1, cursorRank + 1);
                    break;
                case ConsoleKey.DownArrow:
                    cursorRank = Math.Max(0, cursorRank - 1);
                    break;
                case ConsoleKey.Enter:
                case ConsoleKey.Spacebar:
                    HandleSelect();
                    break;
                case ConsoleKey.Escape:
                    selected = null;
                    legalMovesForSelected.Clear();
                    statusMessage = null;
                    break;
                case ConsoleKey.Q:
                    return;
            }

            if (gameOver)
            {
                Render();
                AnsiConsole.MarkupLine("\n[grey]Press any key to exit.[/]");
                Console.ReadKey(true);
                return;
            }
        }
    }

    void HandleSelect()
    {
        GridPos pos = (cursorFile, cursorRank);

        if (selected == null)
        {
            Piece? piece = _board.Get(pos);
            if (piece is null)
            {
                statusMessage = "Empty square.";
                return;
            }

            if (piece.Color != turn)
            {
                statusMessage = $"It's {turn}'s turn.";
                return;
            }

            var moves = GetLegalMoves(pos);
            if (moves.Count == 0)
            {
                statusMessage = "That piece has no legal moves.";
                return;
            }

            selected = pos;
            legalMovesForSelected = moves;
            statusMessage = null;
        }
        else
        {
            GridPos from = selected.Value;

            if (Equals(from, pos))
            {
                selected = null;
                legalMovesForSelected.Clear();
                return;
            }

            Piece? clickedPiece = _board.Get(pos);
            if (clickedPiece is not null && clickedPiece.Color == turn)
            {
                var moves = GetLegalMoves(pos);
                if (moves.Count == 0)
                {
                    statusMessage = "That piece has no legal moves.";
                    selected = null;
                    legalMovesForSelected.Clear();
                    return;
                }

                selected = pos;
                legalMovesForSelected = moves;
                statusMessage = null;
                return;
            }

            if (!ContainsMove(legalMovesForSelected, pos))
            {
                statusMessage = "Illegal move.";
                return;
            }

            MakeMove(from, pos);
            selected = null;
            legalMovesForSelected.Clear();

            var opponent = turn == PieceColor.White ? PieceColor.Black : PieceColor.White;
            bool inCheck = IsInCheck(opponent);
            bool hasMoves = HasAnyLegalMove(opponent);

            if (inCheck && !hasMoves)
            {
                statusMessage = $"Checkmate! {turn} wins!";
                gameOver = true;
            }
            else if (!inCheck && !hasMoves)
            {
                statusMessage = "Stalemate! Draw.";
                gameOver = true;
            }
            else if (inCheck)
            {
                statusMessage = $"{opponent} is in check!";
            }
            else
            {
                statusMessage = null;
            }

            if (!gameOver)
                turn = opponent;
        }
    }

    void MakeMove(GridPos from, GridPos to)
    {
        Piece? piece = _board.Get(from);
        if (piece is null) return;

        piece.Move(_board, to);
    }

    // ===================== MOVE GENERATION =====================

    // Pseudo-legal moves filtered so the own king is not left in check.
    List<GridPos> GetLegalMoves(GridPos from)
    {
        Piece? piece = _board.Get(from);
        if (piece is null) return [];

        List<GridPos> pseudo = piece.PossibleMoves(_board);
        List<GridPos> legal = [];

        foreach (GridPos to in pseudo)
        {
            Piece? savedFrom = _board.Get(from);
            Piece? savedTo = _board.Get(to);

            // simulate move
            _board.SetAt(to, savedFrom?.WithPosition(to));
            _board.SetAt(from, null);

            bool stillInCheck = IsInCheck(piece.Color);

            // undo
            _board.SetAt(from, savedFrom);
            _board.SetAt(to, savedTo);

            if (!stillInCheck)
                legal.Add(to);
        }

        return legal;
    }

    bool IsInCheck(PieceColor color)
    {
        // find king
        GridPos kingPos = (-1, -1);
        bool found = false;
        for (int f = 0; f < BoardSize && !found; f++)
        {
            for (int r = 0; r < BoardSize; r++)
            {
                Piece? p = _board.Get(f, r);
                if (p is { Type: PieceType.King } && p.Color == color)
                {
                    kingPos = (f, r);
                    found = true;
                    break;
                }
            }
        }

        if (!found) return false; // no king found (shouldn't happen)

        var opponent = color == PieceColor.White ? PieceColor.Black : PieceColor.White;

        // any opponent piece able to reach the king square?
        for (int f = 0; f < BoardSize; f++)
        {
            for (int r = 0; r < BoardSize; r++)
            {
                Piece? p = _board.Get(f, r);
                if (p is null || p.Color != opponent) continue;

                if (ContainsMove(p.PossibleMoves(_board), kingPos))
                    return true;
            }
        }

        return false;
    }

    bool HasAnyLegalMove(PieceColor color)
    {
        for (int f = 0; f < BoardSize; f++)
        {
            for (int r = 0; r < BoardSize; r++)
            {
                Piece? p = _board.Get(f, r);
                if (p is null || p.Color != color) continue;

                if (GetLegalMoves((f, r)).Count > 0) return true;
            }
        }
        return false;
    }

    static bool ContainsMove(List<GridPos> moves, GridPos target)
    {
        foreach (GridPos m in moves)
            if (m.File == target.File && m.Rank == target.Rank)
                return true;
        return false;
    }

    // ===================== RENDERING =====================

    void Render()
    {
        AnsiConsole.Clear();

        AnsiConsole.WriteLine();
        AnsiConsole.WriteLine();
        
        Table table = new();
        table.Border(TableBorder.None);
        table.ShowHeaders = false;
        table.HideHeaders();

        table.AddColumn(new TableColumn("").Width(3));
        for (int i = 0; i < BoardSize; i++)
            table.AddColumn(new TableColumn("").Width(3).Centered());

        for (int rank = BoardSize - 1; rank >= 0; rank--)
        {
            List<string> row = [$"[grey]{rank + 1}[/]"];

            for (int file = 0; file < BoardSize; file++)
                row.Add(RenderCell(file, rank));

            table.AddRow(row.ToArray());
        }

        var labelRow = new List<string> { "" };
        for (int file = 0; file < BoardSize; file++)
            labelRow.Add($"[grey]{(char)('a' + file)}[/]");
        table.AddRow(labelRow.ToArray());

        AnsiConsole.Write(table);

        AnsiConsole.WriteLine();
        AnsiConsole.MarkupLine($"Turn: [bold {(turn == PieceColor.White ? "white" : "cyan")}]{turn}[/]");

        if (statusMessage != null)
            AnsiConsole.MarkupLine($"[yellow]{statusMessage}[/]");

        AnsiConsole.WriteLine();
        AnsiConsole.MarkupLine("[grey]Arrows: move cursor   Enter/Space: select / move   Esc: deselect   Q: quit[/]");
    }

    string RenderCell(int file, int rank)
    {
        bool isLightSquare = (file + rank) % 2 == 0;
        Piece? piece = _board.Get(file, rank);

        bool isCursor = file == cursorFile && rank == cursorRank;
        bool isSelected = selected.HasValue && selected.Value.File == file && selected.Value.Rank == rank;
        bool isLegalTarget = ContainsMove(legalMovesForSelected, (file, rank));

        string bgColor;
        if (isSelected)
            bgColor = "yellow";
        else if (isCursor)
            bgColor = "DeepPink1";
        else if (isLegalTarget)
            bgColor = isLightSquare ? "green4" : "darkgreen";
        else
            bgColor = isLightSquare ? "Gray69" : "grey23";

        string content;
        if (piece is null)
        {
            content = $"[on {bgColor}] [/]";
        }
        else
        {
            content = piece.RenderCell(bgColor);
        }

        return content;
    }
}