using ClassLibrary.Enums;

namespace ClassLibrary.Pieces;

internal class Bishop : Piece
{
    private PieceType _type { get; }
    private PieceColor _color { get; }
    public Bishop(PieceType type, PieceColor color) : base(type, color)
    {
        this._type = type;
        this._color = color;
    }

    public override char GetSimbol(PieceColor color)
    {
        char simbol = color == PieceColor.White ? 'B' : 'b';
        return simbol;
    }
}
