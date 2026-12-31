using System;

namespace Pact
{
    /// <summary>시험판(도구/전투_시험)과 같은 결과가 나오도록 맞춘 계산 함수.</summary>
    public static class M
    {
        public static double Clamp(double x, double a = 0, double b = 1) => Math.Min(b, Math.Max(a, x));
        public static double Mix(double a, double b, double t) => a + (b - a) * t;
        public static double Hypot(double a, double b) => Math.Sqrt(a * a + b * b);
        public static double Out(double x) => 1 - Math.Pow(1 - x, 3);
        public static double In(double x) => x * x * x;
        public static double IO(double x) => x * x * (3 - 2 * x);
        public static double Wrap(double a) => a - 2 * Math.PI * Math.Round(a / 2 / Math.PI);
    }

    /// <summary>씨앗값이 같으면 언제나 같은 수가 나온다. 방.js의 RNG와 같은 식이다.</summary>
    public sealed class Rng
    {
        long q;
        public Rng(double seed)
        {
            q = (long)((Math.Floor(seed * 7919) % 2147483646 + 2147483646) % 2147483646) + 1;
            for (int i = 0; i < 5; i++) Next();
        }
        public double Next() { q = q * 16807 % 2147483647; return (q - 1) / 2147483646.0; }
        public double Range(double a, double b) => a + Next() * (b - a);
    }
}
