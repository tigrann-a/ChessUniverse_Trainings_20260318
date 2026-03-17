using ClassLibrary.Enums;

namespace ClassLibrary.Pieces;

internal class Knight : Piece
{
    private PieceType _type { get; }
    private PieceColor _color { get; }
    public Knight(PieceType type, PieceColor color) : base(type, color)
    {
        this._type = type;
        this._color = color;
    }

    public override char GetSimbol(PieceColor color)
    {
        char simbol = color == PieceColor.White ? 'N' : 'n';
        return simbol;
    }
}
