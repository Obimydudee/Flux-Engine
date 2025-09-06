using System.Numerics;

namespace FluxEngine.Libraries.SharkNG.Utilities
{
    internal class Maths
    {
        public static byte Xor(byte in1, byte in2) { return (byte)(in1 ^ in2); }
        public static int Xor(int in1, int in2) { return in1 ^ in2; }

        public static byte shift_right(byte in1, byte shift) { return (byte)(in1 << shift);}
        public static int shift_right(int in1, int shift) { return in1 << shift; }

        public static byte shift_left(byte in1, byte shift) { return (byte)(shift << in1); }
        public static int shift_left(int in1, int shift) { return shift << in1; }
        public static bool IsPrime(BigInteger num)
        {
            if (num <= 1) return false;
            if (num == 2) return true;
            if (num % 2 == 0) return false;

            var boundary = (int)Math.Floor(Math.Sqrt((double)num));

            for (int i = 3; i <= boundary; i += 2)
                if (num % i == 0)
                    return false;

            return true;
        }

        public static BigInteger generate_Prime_Number()
        {
            Random r = new Random(Guid.NewGuid().GetHashCode());
            BigInteger result;
            do
            {
                result = r.Next();
            } while (!IsPrime(result));

            return result;

        }
    }
}
