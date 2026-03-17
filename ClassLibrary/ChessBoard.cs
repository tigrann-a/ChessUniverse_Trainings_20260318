using ClassLibrary.Pieces;
using ClassLibrary.Enums;

namespace ClassLibrary;

public class ChessBoard
{
    public Piece?[,] _squares = new Piece[8, 8];
    public Piece? this[int row, int col]
    {
        get { return _squares[row, col]; }
        set { _squares[row, col] = value; }
    }

    public Piece? this[string coordinate]
    {
        get
        {
            Coords coords = Coords.TryParseCoords(coordinate).Value;

            return _squares[coords.Row, coords.Col];
        }
    }

    public void SetPiecesToSquares()
    {
        _squares[7, 0] = new Rook(PieceType.Rook, PieceColor.White);
        _squares[7, 1] = new Knight(PieceType.Knight, PieceColor.White);
        _squares[7, 2] = new Bishop(PieceType.Bishop, PieceColor.White);
        _squares[7, 3] = new Queen(PieceType.Queen, PieceColor.White);
        _squares[7, 4] = new King(PieceType.King, PieceColor.White);
        _squares[7, 5] = new Knight(PieceType.Knight, PieceColor.White);
        _squares[7, 6] = new Bishop(PieceType.Bishop, PieceColor.White);
        _squares[7, 7] = new Rook(PieceType.Rook, PieceColor.White);

        for (int i = 0; i < 8; i++)
        {
            _squares[6, i] = new Pawn(PieceType.Pawn, PieceColor.White);
            _squares[1, i] = new Pawn(PieceType.Pawn, PieceColor.Black);
        }

        _squares[0, 0] = new Rook(PieceType.Rook, PieceColor.Black);
        _squares[0, 1] = new Knight(PieceType.Knight, PieceColor.Black);
        _squares[0, 2] = new Bishop(PieceType.Bishop, PieceColor.Black);
        _squares[0, 3] = new King(PieceType.King, PieceColor.Black);
        _squares[0, 4] = new Queen(PieceType.Queen, PieceColor.Black);
        _squares[0, 5] = new Knight(PieceType.Knight, PieceColor.Black);
        _squares[0, 6] = new Bishop(PieceType.Bishop, PieceColor.Black);
        _squares[0, 7] = new Rook(PieceType.Rook, PieceColor.Black);
    }

    
}
