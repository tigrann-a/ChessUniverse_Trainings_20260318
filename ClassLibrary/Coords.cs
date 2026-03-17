namespace ClassLibrary;

internal struct Coords
{
    public int Row { get; set; }
    public int Col { get; set; }

    public Coords(int row, int col)
    {
        Row = row;
        Col = col;
    }

    public static Coords? TryParseCoords(string coordinate)
    {
        if (coordinate == null || coordinate.Length != 2)
            return null;

        char file = coordinate[0];
        char rank = coordinate[1];

        int col = file - 'a';
        int row = 7 - (rank - '1');

        return new Coords(row, col);
    }
}
