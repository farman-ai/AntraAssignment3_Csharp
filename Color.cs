namespace ModularApp
{
    public class Color
    {
        public int Red { get; set; }
        public int Green { get; set; }
        public int Blue { get; set; }
        public int Alpha { get; set; }

        public Color(int r, int g, int b, int a)
        {
            Red = r;
            Green = g;
            Blue = b;
            Alpha = a;
        }

        public Color(int r, int g, int b) : this(r, g, b, 255) { }

        public int GetGrayscale()
        {
            return (Red + Green + Blue) / 3;
        }
    }
}