using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MathLibrary
{
    public class Vector : PointVectorBase
    {
        public Vector(double x = 0, double y = 0, double z = 0)
            : base(x, y, z)
        {
        }

    }

    public class Point : PointVectorBase
    {
        public Point(double x = 0, double y = 0, double z = 0)
            : base(x, y, z)
        {
        }
    }
}
