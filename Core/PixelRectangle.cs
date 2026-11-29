using System;

namespace CV_app.Core
{
    public struct PixelRectangle : IEquatable<PixelRectangle>
    {
        public PixelRectangle(int x, int y, int width, int height)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
        }

        public int X { get; private set; }
        public int Y { get; private set; }
        public int Width { get; private set; }
        public int Height { get; private set; }
        public int Right { get { return X + Width; } }
        public int Bottom { get { return Y + Height; } }

        public bool Equals(PixelRectangle other)
        {
            return X == other.X
                && Y == other.Y
                && Width == other.Width
                && Height == other.Height;
        }

        public override bool Equals(object obj)
        {
            return obj is PixelRectangle && Equals((PixelRectangle)obj);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = X;
                hash = (hash * 397) ^ Y;
                hash = (hash * 397) ^ Width;
                hash = (hash * 397) ^ Height;
                return hash;
            }
        }

        public override string ToString()
        {
            return string.Format("({0},{1},{2},{3})", X, Y, Width, Height);
        }
    }
}
