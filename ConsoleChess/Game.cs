using ConsoleChess.Pieces;
using Spectre.Console;

namespace ConsoleChess;

class Game
{
    Grid _board = new (8, 8); // [file, rank] file=0..7 (a-h), rank=0..7 (1-8)
    PieceColor turn = PieceColor.White;
    string? statusMessage = null;
    (int file, int rank)? selected = null;
    List<(int file, int rank)> legalMoves = new();

    public Game()
    {
        SetupBoard();
    }

    void SetupBoard()
    {
        for (int f = 0; f < 8; f++)
        for (int r = 0; r < 8; r++)
            _board[f, r] = Piece.Empty;

        PieceType[] backRank = { PieceType.Rook, PieceType.Knight, PieceType.Bishop, PieceType.Queen, PieceType.King, PieceType.Bishop, PieceType.Knight, PieceType.Rook };

        for (int f = 0; f < 8; f++)
        {
            _board[f, 1] = new Piece { Color = PieceColor.White, Type = PieceType.Pawn };
            _board[f, 6] = new Piece { Color = PieceColor.Black, Type = PieceType.Pawn };
            _board[f, 0] = new Piece { Color = PieceColor.White, Type = backRank[f] };
            _board[f, 7] = new Piece { Color = PieceColor.Black, Type = backRank[f] };
        }
    }

    public void Run()
    {
        while (true)
        {
            AnsiConsole.Clear();
            DrawBoard();

            if (statusMessage != null)
            {
                AnsiConsole.MarkupLine($"[yellow]{statusMessage}[/]");
                statusMessage = null;
            }

            AnsiConsole.MarkupLine($"[bold]{turn}[/]'s turn. Enter move like [green]e2 e4[/] (or 'quit'):");
            var input = Console.ReadLine();

            if (input == null) continue;
            input = input.Trim().ToLower();

            if (input == "quit" || input == "exit")
                break;

            if (!TryParseMove(input, out var from, out var to))
            {
                statusMessage = "Invalid input format. Use e.g. 'e2 e4'.";
                continue;
            }

            if (!IsInsideBoard(from) || !IsInsideBoard(to))
            {
                statusMessage = "Move out of bounds.";
                continue;
            }

            var piece = _board[from.file, from.rank];
            if (piece.IsEmpty)
            {
                statusMessage = "No piece on the source square.";
                continue;
            }

            if (piece.Color != turn)
            {
                statusMessage = $"It's {turn}'s turn.";
                continue;
            }

            var moves = GetLegalMoves(from);
            if (!moves.Contains(to))
            {
                statusMessage = "Illegal move for that piece.";
                continue;
            }

            // Make the move
            MakeMove(from, to);

            // Check for check/checkmate on opponent
            var opponent = turn == PieceColor.White ? PieceColor.Black : PieceColor.White;
            bool inCheck = IsInCheck(opponent);
            bool hasMoves = HasAnyLegalMove(opponent);

            if (inCheck && !hasMoves)
            {
                AnsiConsole.Clear();
                DrawBoard();
                AnsiConsole.MarkupLine($"[bold red]Checkmate! {turn} wins![/]");
                break;
            }
            else if (!inCheck && !hasMoves)
            {
                AnsiConsole.Clear();
                DrawBoard();
                AnsiConsole.MarkupLine("[bold yellow]Stalemate! Draw.[/]");
                break;
            }
            else if (inCheck)
            {
                statusMessage = $"{opponent} is in check!";
            }

            turn = opponent;
        }

        AnsiConsole.MarkupLine("[grey]Game ended. Press Enter to exit.[/]");
        Console.ReadLine();
    }

    bool TryParseMove(string input, out (int file, int rank) from, out (int file, int rank) to)
    {
        from = (0, 0);
        to = (0, 0);

        var parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 2) return false;

        if (!TryParseSquare(parts[0], out from)) return false;
        if (!TryParseSquare(parts[1], out to)) return false;

        return true;
    }

    bool TryParseSquare(string sq, out (int file, int rank) result)
    {
        result = (0, 0);
        if (sq.Length != 2) return false;

        char fileChar = sq[0];
        char rankChar = sq[1];

        if (fileChar < 'a' || fileChar > 'h') return false;
        if (rankChar < '1' || rankChar > '8') return false;

        result = (fileChar - 'a', rankChar - '1');
        return true;
    }

    bool IsInsideBoard((int file, int rank) pos) => pos.file >= 0 && pos.file < 8 && pos.rank >= 0 && pos.rank < 8;

    void MakeMove((int file, int rank) from, (int file, int rank) to)
    {
        var piece = _board[from.file, from.rank];

        // Pawn promotion (auto-promote to Queen)
        if (piece.Type == PieceType.Pawn && (to.rank == 0 || to.rank == 7))
        {
            piece.Type = PieceType.Queen;
        }

        _board[to.file, to.rank] = piece;
        _board[from.file, from.rank] = Piece.Empty;
    }

    // Get all pseudo-legal moves for a piece, then filter out moves that leave own king in check
    List<(int file, int rank)> GetLegalMoves((int file, int rank) from)
    {
        var piece = _board[from.file, from.rank];
        var pseudo = GetPseudoLegalMoves(from, piece);
        var legal = new List<(int file, int rank)>();

        foreach (var to in pseudo)
        {
            // simulate move
            var savedFrom = _board[from.file, from.rank];
            var savedTo = _board[to.file, to.rank];

            _board[to.file, to.rank] = savedFrom;
            _board[from.file, from.rank] = Piece.Empty;

            bool stillInCheck = IsInCheck(piece.Color);

            // undo
            _board[from.file, from.rank] = savedFrom;
            _board[to.file, to.rank] = savedTo;

            if (!stillInCheck)
                legal.Add(to);
        }

        return legal;
    }

    List<(int file, int rank)> GetPseudoLegalMoves((int file, int rank) from, Piece piece)
    {
        var moves = new List<(int file, int rank)>();

        switch (piece.Type)
        {
            case PieceType.Pawn:
                AddPawnMoves(from, piece, moves);
                break;
            case PieceType.Knight:
                AddKnightMoves(from, piece, moves);
                break;
            case PieceType.Bishop:
                AddSlidingMoves(from, piece, moves, new[] { (1, 1), (1, -1), (-1, 1), (-1, -1) });
                break;
            case PieceType.Rook:
                AddSlidingMoves(from, piece, moves, new[] { (1, 0), (-1, 0), (0, 1), (0, -1) });
                break;
            case PieceType.Queen:
                AddSlidingMoves(from, piece, moves, new[] { (1, 0), (-1, 0), (0, 1), (0, -1), (1, 1), (1, -1), (-1, 1), (-1, -1) });
                break;
            case PieceType.King:
                AddKingMoves(from, piece, moves);
                break;
        }

        return moves;
    }

    void AddPawnMoves((int file, int rank) from, Piece piece, List<(int file, int rank)> moves)
    {
        int dir = piece.Color == PieceColor.White ? 1 : -1;
        int startRank = piece.Color == PieceColor.White ? 1 : 6;

        // forward one
        var oneAhead = (from.file, from.rank + dir);
        if (IsInsideBoard(oneAhead) && _board[oneAhead.Item1, oneAhead.Item2].IsEmpty)
        {
            moves.Add(oneAhead);

            // forward two from start
            if (from.rank == startRank)
            {
                var twoAhead = (from.file, from.rank + 2 * dir);
                if (IsInsideBoard(twoAhead) && _board[twoAhead.Item1, twoAhead.Item2].IsEmpty)
                    moves.Add(twoAhead);
            }
        }

        // captures
        foreach (int df in new[] { -1, 1 })
        {
            var diag = (from.file + df, from.rank + dir);
            if (IsInsideBoard(diag))
            {
                var target = _board[diag.Item1, diag.Item2];
                if (!target.IsEmpty && target.Color != piece.Color)
                    moves.Add(diag);
            }
        }
        // (En passant not implemented)
    }

    void AddKnightMoves((int file, int rank) from, Piece piece, List<(int file, int rank)> moves)
    {
        var offsets = new[] { (1, 2), (2, 1), (2, -1), (1, -2), (-1, -2), (-2, -1), (-2, 1), (-1, 2) };
        foreach (var (df, dr) in offsets)
        {
            var to = (from.file + df, from.rank + dr);
            if (!IsInsideBoard(to)) continue;
            var target = _board[to.Item1, to.Item2];
            if (target.IsEmpty || target.Color != piece.Color)
                moves.Add(to);
        }
    }

    void AddSlidingMoves((int file, int rank) from, Piece piece, List<(int file, int rank)> moves, (int, int)[] directions)
    {
        foreach (var (df, dr) in directions)
        {
            int f = from.file + df;
            int r = from.rank + dr;
            while (f >= 0 && f < 8 && r >= 0 && r < 8)
            {
                var target = _board[f, r];
                if (target.IsEmpty)
                {
                    moves.Add((f, r));
                }
                else
                {
                    if (target.Color != piece.Color)
                        moves.Add((f, r));
                    break;
                }
                f += df;
                r += dr;
            }
        }
    }

    void AddKingMoves((int file, int rank) from, Piece piece, List<(int file, int rank)> moves)
    {
        for (int df = -1; df <= 1; df++)
        {
            for (int dr = -1; dr <= 1; dr++)
            {
                if (df == 0 && dr == 0) continue;
                var to = (from.file + df, from.rank + dr);
                if (!IsInsideBoard(to)) continue;
                var target = _board[to.Item1, to.Item2];
                if (target.IsEmpty || target.Color != piece.Color)
                    moves.Add(to);
            }
        }
        // (Castling not implemented)
    }

    bool IsInCheck(PieceColor color)
    {
        // find king
        (int file, int rank) kingPos = (-1, -1);
        for (int f = 0; f < 8; f++)
        {
            for (int r = 0; r < 8; r++)
            {
                var p = _board[f, r];
                if (p.Type == PieceType.King && p.Color == color)
                {
                    kingPos = (f, r);
                    break;
                }
            }
            if (kingPos.file != -1) break;
        }

        if (kingPos.file == -1) return false; // no king found (shouldn't happen)

        var opponent = color == PieceColor.White ? PieceColor.Black : PieceColor.White;

        // check if any opponent piece can move to kingPos (pseudo-legal, ignoring own check)
        for (int f = 0; f < 8; f++)
        {
            for (int r = 0; r < 8; r++)
            {
                var p = _board[f, r];
                if (p.IsEmpty || p.Color != opponent) continue;

                var pseudo = GetPseudoLegalMoves((f, r), p);
                if (pseudo.Contains(kingPos))
                    return true;
            }
        }

        return false;
    }

    bool HasAnyLegalMove(PieceColor color)
    {
        for (int f = 0; f < 8; f++)
        {
            for (int r = 0; r < 8; r++)
            {
                var p = _board[f, r];
                if (p.IsEmpty || p.Color != color) continue;

                var legal = GetLegalMoves((f, r));
                if (legal.Count > 0) return true;
            }
        }
        return false;
    }

    void DrawBoard()
    {
        var table = new Table();
        table.Border(TableBorder.Square);
        table.ShowHeaders = false;

        // Add 9 columns: 1 for rank labels + 8 for files
        table.AddColumn(new TableColumn("").Width(3));
        for (int i = 0; i < 8; i++)
            table.AddColumn(new TableColumn("").Width(3).Centered());

        // Rows from rank 8 down to rank 1 (top to bottom)
        for (int rank = 7; rank >= 0; rank--)
        {
            var row = new List<string> { $"[grey]{rank + 1}[/]" };

            for (int file = 0; file < 8; file++)
            {
                bool isLightSquare = (file + rank) % 2 == 0;
                string squareChar = isLightSquare ? "X" : "O";

                var piece = _board[file, rank];
                string cellContent;

                if (piece.IsEmpty)
                {
                    cellContent = $"[grey]{squareChar}[/]";
                }
                else
                {
                    string symbol = piece.Symbol();
                    string color = piece.Color == PieceColor.White ? "white" : "blue";
                    cellContent = $"[bold {color}]{symbol}[/]";
                }

                row.Add(cellContent);
            }

            table.AddRow(row.ToArray());
        }

        // File labels row
        var labelRow = new List<string> { "" };
        for (int file = 0; file < 8; file++)
            labelRow.Add($"[grey]{(char)('a' + file)}[/]");
        table.AddRow(labelRow.ToArray());

        AnsiConsole.Write(table);
    }
}