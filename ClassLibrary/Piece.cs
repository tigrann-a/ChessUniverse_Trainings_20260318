using ClassLibrary.Enums;
using System.Drawing;

namespace ClassLibrary;

public class Piece
{
    public PieceType type { get; }
    public PieceColor color { get; }

    public Piece(PieceType type, PieceColor color)
    {
        this.type = type;
        this.color = color;
    }

    public virtual char GetSimbol(PieceColor color)
    {
        return '?';
    }
}
