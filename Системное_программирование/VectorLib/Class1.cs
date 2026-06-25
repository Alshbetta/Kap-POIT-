namespace VectorLib
{
    public class Vector
    {
        public double x; 
        public double y; 
        public double z;  

        public Vector(double x, double y, double z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }

        public Vector Product(Vector b)
        {
            double cx = this.y * b.z - this.z * b.y;
            double cy = this.z * b.x - this.x * b.z;
            double cz = this.x * b.y - this.y * b.x;
            return new Vector(cx, cy, cz);
        }
    }
}