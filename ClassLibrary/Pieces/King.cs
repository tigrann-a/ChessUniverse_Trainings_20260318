using ClassLibrary.Enums;

namespace ClassLibrary.Pieces
{
    public class King : Piece
    {
        private PieceType _type { get; }
        private PieceColor _color { get; }
        public King(PieceType type, PieceColor color) : base(type, color)
        {
            this._type = type;
            this._color = color;
        }

        public override char GetSimbol(PieceColor color)
        {
            char simbol = color == PieceColor.White ? 'K' : 'k';
            return simbol;
        }

    }
}
