using ClassLibrary.Enums;

namespace ClassLibrary.Pieces;

internal class Pawn : Piece
{
    private PieceType _type { get; }
    private PieceColor _color { get; }
    public Pawn(PieceType type, PieceColor color) : base(type, color)
    {
        this._type = type;
        this._color = color;
    }

    public override char GetSimbol(PieceColor color)
    {
        char simbol = color == PieceColor.White ? 'P' : 'p';
        return simbol;
    }
}
