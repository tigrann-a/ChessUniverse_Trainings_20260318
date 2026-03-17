using ClassLibrary.Enums;

namespace ClassLibrary.Pieces;

internal class Rook : Piece
{
    private PieceType _type { get; }
    private PieceColor _color { get; }
    public Rook(PieceType type, PieceColor color) : base(type, color)
    {
        this._type = type;
        this._color = color;
    }

    public override char GetSimbol(PieceColor color)
    {
        char simbol = color == PieceColor.White ? 'R' : 'r';
        return simbol;
    }
}
