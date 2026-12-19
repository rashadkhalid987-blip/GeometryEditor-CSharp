

using System.Drawing;

namespace MathLibrary
{
    public class PointVectorBase
    {
        public const double Tolerance = 1E-10;
        public double X {  get; set; }
        public double Y { get; set; }
        public double Z { get; set; }

        protected PointVectorBase(double x = 0, double y =0, double z =0  ) 
        {
            this .X = x;
            this .Y = y;
            this .Z = z;
       
        }
        protected PointVectorBase( PointVectorBase sourcePvBase)
        {
            X = sourcePvBase.X;
            Y = sourcePvBase.Y;
            Z = sourcePvBase.Z;
        }
        protected double CalculateDistanceTo( PointVectorBase endPvBase)
        {
            double dx = endPvBase.X - X;
            double dy = endPvBase.Y - Y;
            double dz = endPvBase.Z - Z;

            return Math.Sqrt(dx * dx + dy * dy + dz * dz);
        }
        // noch einmal wie funktioniert genau im Hintergrund
        protected PointVectorBase CalculateSum(params Vector[] addends)
        {
            PointVectorBase sum = new PointVectorBase(X, Y, Z);

            foreach (Vector v in addends)
            {
                sum.X += v.X;
                sum.Y += v.Y;
                sum.Z += v.Z;
            }

            return sum;
        }

        public Point AsPoint()
        {
            return new  Point(X, Y, Z);
        }
        public Vector AsVector()
        {
            return new Vector(X, Y, Z);
        }

        /// <summary>
        /// Gibt die Koordinaten als Zeichenfolge zurück.
        /// </summary>
        /// <returns>Die Koordinaten als Text.</returns>

        public override string ToString()
        {
            return $"({X}, {Y}, {Z})";
        }




    }
}
