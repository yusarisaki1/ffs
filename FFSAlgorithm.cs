// ------------------------------------------------------------
// Copyright (c) 2025
// Authors: Rinto Yusriski, Mohammad Mi’Radj Isnaini, Suprayogi, 
//          Sri Raharno, Kim Hua Tan, Abdul Hakim Halim
//
// This file is part of the Batch Scheduling Program for 
// Flexible Flow Shop (FFS).
//
// Licensed under the MIT License.
// You may obtain a copy of the License at
//     https://opensource.org/licenses/MIT
//
// Permission is hereby granted, free of charge, to any person 
// obtaining a copy of this software and associated documentation 
// files (the "Software"), to deal in the Software without 
// restriction, including without limitation the rights to use, 
// copy, modify, merge, publish, distribute, sublicense, and/or 
// sell copies of the Software, and to permit persons to whom 
// the Software is furnished to do so, subject to the following 
// conditions:
//
// The above copyright notice and this permission notice shall 
// be included in all copies or substantial portions of the Software.
//
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, 
// EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES 
// OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND 
// NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT 
// HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, 
// WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING 
// FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR 
// OTHER DEALINGS IN THE SOFTWARE.
// ------------------------------------------------------------

namespace FFS
{
    using System;

    public static partial class FFSAlgorithm
    {
        private static partial class Empty
        {
            /// <summary>
            /// The <see langword="static"/> variable constructor of the <see cref="Empty"/> class.
            /// </summary>
            static Empty()
            {
                DoubleArray = [];
                DoubleJagged = [];
            }

            /// <summary>
            /// The cached instance of the <see cref="double"/>-precision floating-point array that has zero length (empty).
            /// </summary>
            internal static readonly double[] DoubleArray;

            /// <summary>
            /// The cached instance of the <see cref="double"/>-precision floating-point jagged arrays that has zero length (empty).
            /// </summary>
            internal static readonly double[][] DoubleJagged;
        }

        /// <summary>
        /// Find the <b>U</b> vector based on given <paramref name="K"/> (stages) number, <paramref name="M"/> (machines) array, and <paramref name="t"/> (processing time) array.<br/>
        /// The <b>U</b> is the accumulation of sigma (Σ) value of the <paramref name="t"/>/<paramref name="M"/> from stage j=0..i, where i = 0..(K-1).<br/>
        /// </summary>
        /// <param name="K">The number of stages (K) of the flow shop in the current schedule, the minimum stages for FFS algorithm is two (2).</param>
        /// <param name="M">The number of machines (M) at each stage of the flow shop in the current schedule. The length must equal to <paramref name="K"/>.</param>
        /// <param name="t">The processing time (p) of each product at each stage of the flow shop in the current schedule. The length must equal to <paramref name="K"/>.</param>
        /// <returns>The <b>U</b> vector as <see cref="double"/>-precision floating-point array. The length of the <b>U</b> array is always equal to the <paramref name="K"/> number.</returns>
        public static double[] FindU(int K, int[] M, double[] t)
        {
            if (K < 1) return Empty.DoubleArray;
            var U = new double[K];
            for (var i = 1; i < U.Length; i++)
            {
                var sigma = 0.0;
                for (var a = 0; a < i; a++)
                {
                    sigma += t[a] / M[a];
                }
                U[i] = sigma;
            }
            return U;
        }

        /// <summary>
        /// Find the <b>V</b> vector based on given <paramref name="K"/> (stages) number, <paramref name="M"/> (machines) array, and <paramref name="t"/> (processing time) array.<br/>
        /// The <b>V</b> is the accumulation of sigma (Σ) value of the <paramref name="t"/>/<paramref name="M"/> from stage one (1) to stage j=i+1..0, where i=0..(K-2).<br/>
        /// </summary>
        /// <param name="K">The number of stages (K) of the flow shop in the current schedule, the minimum stages for FFS algorithm is two (2).</param>
        /// <param name="M">The number of machines (M) at each stage of the flow shop in the current schedule. The length must equal to <paramref name="K"/>.</param>
        /// <param name="t">The processing time (p) of each product at each stage of the flow shop in the current schedule. The length must equal to <paramref name="K"/>.</param>
        /// <returns>The <b>V</b> vector as <see cref="double"/>-precision floating-point array. The length of the <b>U</b> array is always equal to the <paramref name="K"/> number.</returns>
        public static double[] FindV(int K, int[] M, double[] t)
        {
            if (K < 1) return Empty.DoubleArray;
            var varray = new double[K];
            for (var i = 0; i < varray.Length; i++)
            {
                if (i == K - 1) break;
                var sigma = 0.0;
                for (var b = i + 1; b < K; b++)
                {
                    sigma += t[b] / M[b];
                }
                varray[i] = sigma;
            }
            return varray;
        }

        public static double[] FindT(int K, int[] M, double[] t, double[] s)
        {
            if (K < 1) return Empty.DoubleArray;
            var T = new double[K];
            for (var i = K - 2; i >= 0; i--)
            {
                var left = (t[i + 1] / M[i + 1]) + (t[i] / M[i]) + s[i];
                var right = (t[i + 1] / M[i + 1]) + s[i + 1];
                T[i] = left - right;
            }
            return T;
        }

        public static double[] FindW(double d, int K, int[] M, double[] t, double[] s, double[] U, double[] V)
        {
            if (K < 1) return [];
            var W = new double[K];
            for (var m = 0; m < W.Length; m++)
            {
                W[m] = (M[m] * (d - U[m] - V[m] + s[m])) / t[m];
            }
            return W;
        }

        public static double FindTheta(double[] T)
        {
            if (T is null || T.Length == 0) return 0;
            double theta = 0;
            for (var i = T.Length - 2; i >= 0; --i)
            {
                if (T[i] < 0) theta += T[i];
            }
            return theta;
        }

        public static int FindC(double n, double d, int K, int[] M, double[] t, double[] s, double[] U, double[] V)
        {
            var T = FindT(K, M, t, s);
            var theta = FindTheta(T);
            var carray = new double[K];
            double largest = 0;
            var index_largest = 0;
            var nmaxes = new int[K];
            for (var c = 0; c < K; c++)
            {
                var G = FindG(U[c], M[c], t[c]);
                var H = FindH(G, V[c], U[c], s[c]);
                var Z = FindZ(n, d, M[c], t[c], s[c], U[c], V[c], theta, G);
                var Nmax = FindNmax(n, U[c], M[c], t[c], s[c]);
                carray[c] = Math.Min(Math.Abs((-Z * G) / H), Nmax);
                nmaxes[c] = Nmax;
                if (carray[c] > largest)
                {
                    largest = carray[c];
                    index_largest = c;
                }
            }
            return index_largest;
        }

        public static double FindZ(double n, double d, double Mc, double tc, double sc, double Uc, double Vc, double theta, double G)
        {
            var a = (n * tc) / Mc;
            var b = ((Uc - Vc) * sc) / (2 * G);
            var c = sc + d + theta;
            return a + b - c;
        }

        public static double FindG(double Uc, double Mc, double tc)
            => Uc * Mc + tc;

        public static double FindH(double G, double Vc, double Uc, double sc)
            => (2 * G + Vc - Uc) * sc;

        public static double FindA(double sc, double G, double Vc, double Uc)
            => ((Vc + 2 * G - Uc) * sc) / (2 * G);

        public static int FindNmax(double n, double Uc, double Mc, double tc, double sc)
            => (int)Math.Floor(0.5 + Math.Sqrt((0.25 + (2 * n * (Uc * Mc + tc))) / sc));

        public static int FindNmax1(double n, double G, double sc)
            => (int)Math.Floor(0.5 + Math.Sqrt((0.25 + (2 * n * G)) / sc));

        public static int FindNmax2(double Z, double A)
            => (int)Math.Ceiling(-Z / (2 * A));

        public static int FindN0(double n, double sc, double Vc, double Uc, int Nmax1, double H, double G)
        {
            if (H == 0)
            {
                return Nmax1;
            }
            var N01 = Math.Sqrt(2 * G * n * sc * H * (Vc + 2 * Uc));
            var N02 = sc * H;
            var N0A = N01 / N02;
            return (int)Math.Floor(N0A);
        }

        public static int FindN(int N0, int Nmax)
            => Math.Min(N0, Nmax);

        public static double[] FindQ(double n, double sc, double G, int N)
        {
            var G2 = G * 2;
            var Q = new double[N];
            var sumQ = 0.0;
            for (var i = 0; i < Q.Length; i++)
            {
                Q[i] = (n / N) + (((N + 1) * sc) / G2) - (((i + 1) * sc) / G);
                sumQ += Q[i];
            }
            if (sumQ != n)
            {
                throw new FFSException($"The sum of all batch size (Q={sumQ}) is not equal to the total product demand (n={n}). This is definitely bugs, please check the logic of \"FindQ\" function in the FFS algorithm class. ");
            }
            return Q;
        }

        public static double SigmaTm(int[] M, double[] t, int start, int ends)
        {
            var sigma = 0.0;
            while (start <= ends) sigma += t[start] / M[start++];
            return sigma;
        }

        public static void Schedule(double n, double d, int K, int[] M, double[] t, double[] s, double[] Q, out double[][] Lm, out double[][] Bm, out double[][] Cm, out double[] TF, out double TFa, out bool error)
        //public static void Schedule(double n, double d, int K, int[] M, double[] t, double[] s, double[] Q, out double[][] Lm, out double[][] Bm, out double[][] Cm, out GanttPoint[] points, out double[] TF, out double TFa, out bool error)
        {
            if (K < 1 || Q is null || Q.Length < 1)
            {
                Lm = Empty.DoubleJagged;
                Bm = Empty.DoubleJagged;
                Cm = Empty.DoubleJagged;
                //points = [];
                TF = Empty.DoubleArray;
                TFa = 0;
                error = true;
                return;
            }
            var N = Q.Length;
            var L = new double[N][];
            var B = new double[N][];
            var C = new double[N][];
            //var axis = new GanttPoint[K * N];
            var F = new double[N];
            var sumTF = 0.0;
            for (var i = 0; i < L.Length; i++)
            {
                L[i] = new double[K];
                B[i] = new double[K];
                C[i] = new double[K];
            }
            var isError = false;
            //var cursor = 0;
            for (var i = 0; i < Q.Length; i++)
            {
                var Qi = Q[i];
                for (var m = K - 1; m >= 0; m--)
                {
                    double Lim;
                    if (i == 0)
                    {
                        Lim = (double)(Qi * SigmaTm(M, t, m, K - 1));
                    }
                    else
                    {
                        if (m == K - 1)
                        {
                            Lim = ((double)(L[i - 1][m] + s[m] + (t[m] / M[m]) * Qi));
                        }
                        else
                        {
                            Lim = ((double)(Math.Max(L[i][m + 1], L[i - 1][m] + s[m]) + (t[m] / M[m]) * Qi));
                        }
                    }
                    var Bim = d - Lim;
                    var Cim = Bim + (t[m] / M[m] * Qi);
                    if (!isError && (Bim < 0 || double.IsNaN(Bim) || double.IsInfinity(Bim))) isError = true;
                    L[i][m] = Lim;
                    B[i][m] = Bim;
                    C[i][m] = Cim;
                    F[i] = i == 0 ? Lim * Qi : (d - Bim) * Qi;
                    //axis[cursor++] = new GanttPoint(i + 1, m + 1, Bim, Cim, s[m]);
                }
                sumTF += F[i];
            }
            Lm = L;
            Bm = B;
            Cm = C;
            //points = axis;
            TF = F;
            TFa = sumTF;
            error = isError;
        }
    }
}
