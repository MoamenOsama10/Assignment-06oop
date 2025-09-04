using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_06oop.Q1
{
    public class Point3D : IComparable
    {
        public int X { get; set; }

        public int Y { get; set; }

        public int Z { get; set; }

        public Point3D(int _x, int _y, int _z)
        {
            X = _x;
            Y = _y;
            Z = _z;
        }

        public Point3D(int _x, int _y) : this(_x, _y, 0)
        {
        }

        public Point3D(int _x) : this(_x, 0, 0)
        {
        }

        public override string ToString()
        {
            return $"“Point Coordinates: ({X},{Y},{Z})";
        }

        public static Point3D CreatePoint3D()
        {
            int x, y, z;
            do
            {
                Console.WriteLine("Enter X coordinate: ");

            } while (!int.TryParse(Console.ReadLine(), out x));

            do
            {
                Console.WriteLine("Enter Y coordinate: ");

            } while (!int.TryParse(Console.ReadLine(), out y));

            do
            {
                Console.WriteLine("Enter Z coordinate: ");

            } while (!int.TryParse(Console.ReadLine(), out z));

            return new Point3D(x, y, z);
        }


        public static bool operator ==(Point3D P1, Point3D P2)
        {
            return P1.X == P2.X && P1.Y == P2.Y && P1.Z == P2.Z;
        }

        public static bool operator !=(Point3D P1, Point3D P2)
        {
            return P1.X != P2.X || P1.Y != P2.Y || P1.Z != P2.Z;
        }


        public static void SortArrayOfPoints(Point3D[] arrayOfPoints)
        {
            Array.Sort(arrayOfPoints);
        }

        public int CompareTo(object obj)
        {
            Point3D p = obj as Point3D;

            if (X > p.X)
            {
                return 1;
            }
            else if (X < p.X)
                return -1;
            else
            {
                if (Y > p.Y)
                    return 1;
                else if (Y < p.Y)
                    return -1;

                return 0;
            }
        }


        public static void PrintArray(Point3D[] arrayOfPoints)
        {
            foreach (var point in arrayOfPoints)
            {
                Console.WriteLine(point);
            }
        }
    }
}
