using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FractionForm
{
    internal class Fraction
    {
        public int Numerator { get; private set; }    // Tử số
        public int Denominator { get; private set; }  // Mẫu số

        public Fraction(int numerator, int denominator)
        {
            if (denominator == 0)
                throw new ArgumentException("Mẫu số phải khác 0");

            Numerator = numerator;
            Denominator = denominator;
            Simplify(); // Rút gọn ngay khi khởi tạo
        }

        // Hàm tính UCLN (Euclid)
        private int GCD(int a, int b)
        {
            a = Math.Abs(a);
            b = Math.Abs(b);
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }

        // Hàm rút gọn phân số
        private void Simplify()
        {
            int gcd = GCD(Numerator, Denominator);
            Numerator /= gcd;
            Denominator /= gcd;

            // Đưa dấu về tử số
            if (Denominator < 0)
            {
                Numerator = -Numerator;
                Denominator = -Denominator;
            }
        }

        // In phân số ra dạng tử/mẫu
        public override string ToString()
        {
            return $"{Numerator}/{Denominator}";
        }

        // =============================
        // Các phép toán mở rộng (nếu cần)
        // =============================
        public Fraction Add(Fraction other)
        {
            int tu = Numerator * other.Denominator + other.Numerator * Denominator;
            int mau = Denominator * other.Denominator;
            return new Fraction(tu, mau);
        }

        public Fraction Subtract(Fraction other)
        {
            int tu = Numerator * other.Denominator - other.Numerator * Denominator;
            int mau = Denominator * other.Denominator;
            return new Fraction(tu, mau);
        }

        public Fraction Multiply(Fraction other)
        {
            int tu = Numerator * other.Numerator;
            int mau = Denominator * other.Denominator;
            return new Fraction(tu, mau);
        }

        public Fraction Divide(Fraction other)
        {
            if (other.Numerator == 0)
                throw new DivideByZeroException("Không thể chia cho 0");

            int tu = Numerator * other.Denominator;
            int mau = Denominator * other.Numerator;
            return new Fraction(tu, mau);
        }

        public Fraction Inverse()
        {
            if (Numerator == 0)
                throw new InvalidOperationException("Không thể nghịch đảo phân số có tử số = 0");

            return new Fraction(Denominator, Numerator);
        }
    }
}
