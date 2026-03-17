using ClassLibrary;

ChessBoard chessBoard = new ChessBoard();
chessBoard.SetPiecesToSquares();
PrintBoard(chessBoard);


void PrintBoard(ChessBoard board)
{
    for (int row = 0; row < 8; row++)
    {
        for (int col = 0; col < 8; col++)
        {
            Piece? piece = board._squares[row, col];
            if (piece != null)
            {
                Console.Write(piece.GetSimbol(piece.color) + " ");
            }
            else
            {
                Console.Write(". ");
            }
        }
        Console.WriteLine();
    }
}