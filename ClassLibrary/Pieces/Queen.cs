using ClassLibrary.Enums;

namespace ClassLibrary.Pieces
{
    public class Queen : Piece
    {
        private PieceType _type { get; }
        private PieceColor _color { get; }
        public Queen(PieceType type, PieceColor color) : base(type, color)
        {
            this._type = type;
            this._color = color;
        }

        public override char GetSimbol(PieceColor color)
        {
            char simbol = color == PieceColor.White ? 'Q' : 'q';
            return simbol;
        }
    }
}
