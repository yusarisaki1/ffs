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
    using System.Collections.Generic;

    /// <summary>
    /// Represents the implementation of the flexible flowshop scheduling (FFS) algorithm. This class is not inheritable.
    /// </summary>
    public static partial class FFSAlgorithm
    {
        /* * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * 
         * 
         *  Programmer Notes:
         *           
         *  1. This class is a static class that contains the implementation of the flexible flowshop scheduling (FFS) algorithm.
         *  2. All of undocumented methods is the part of a formula, it should be expresses as variable of computation.
         *  3. Use the "Compute" function with correct parameters to compute the scheduling, and retrieve the scheduling summary.
         *  4. Use the "Enumerate" function with correct parameters to enumerate all possible scheduling, and retrieve the best scheduling summary.
         *  5. Use the "Calculate" function if you want to schedule a parameters with custom "c", "N", and "Q" values.
         *  
         *                                                      -rzq-
         *                                                      
         * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * * **/

        /// <summary>
        /// The <see cref="Empty"/> class stores the cached empty arrays, so they always be singleton.
        /// </summary>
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
        /// A helper function to calculate the sum of t/M in specified range.
        /// Note that this function is not check the validity of the parameters.
        /// Make sure you are specifying the correct parameter, such as boundaries.
        /// </summary>
        /// <param name="M"></param>
        /// <param name="t"></param>
        /// <param name="start"></param>
        /// <param name="ends"></param>
        /// <returns></returns>
        private static double SigmaTm(int[] M, double[] t, int start, int ends)
        {
            var sigma = 0.0;
            while (start <= ends) sigma += t[start] / M[start++];
            return sigma;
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

        // Those three functions are the part of calculation formula, should be used as is.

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

        /// <summary>
        /// Find the index of the referenced stage that used to compute the current schedule.<br/>
        /// Note that the index of the referenced stage is represented as zero-based number.<br/>
        /// </summary>
        /// <param name="n">The number of demand (n).</param>
        /// <param name="d">The due date (d).</param>
        /// <param name="K">The number of stages (K).</param>
        /// <param name="M">The number of machines in every of stages.</param>
        /// <param name="t">The processing time (t) in every of stages.</param>
        /// <param name="s">The setup time (s) in every of stages.</param>
        /// <param name="U">The variable U from <see cref="FindU(int, int[], double[])"/> function.</param>
        /// <param name="V">The variable V from <see cref="FindV(int, int[], double[])"/> function.</param>
        /// <returns>The index of the referenced stage (zero based number) that used to compute the current schedule.</returns>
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

        // Those four functions are the part of calculation formula, should be used as is.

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

        /// <summary>
        /// Find the maximum possible number of batches (Nmax) that can be scheduled based on given parameters.<br/>
        /// </summary>
        /// <param name="n">The number of demand (n), must be greater than zero (0).</param>
        /// <param name="Uc">The element of U array at the referenced stage (c) index.</param>
        /// <param name="Mc">The number of machines (M) at the referenced stage (c) index.</param>
        /// <param name="tc">The processing time (t) value at the referenced stage (c) index.</param>
        /// <param name="sc">The setup time (t) value at the referenced stage (c) index.</param>
        /// <returns>The maximum possible number of batches (Nmax) that can be scheduled, as <see cref="int"/>-32 bit signed integer.</returns>
        public static int FindNmax(double n, double Uc, double Mc, double tc, double sc)
            => (int)Math.Floor(0.5 + Math.Sqrt((0.25 + (2 * n * (Uc * Mc + tc))) / sc));

        // Those two functions are the part of calculation formula, should be used as is.

        public static int FindNmax1(double n, double G, double sc)
            => (int)Math.Floor(0.5 + Math.Sqrt((0.25 + (2 * n * G)) / sc));

        public static int FindNmax2(double Z, double A)
            => (int)Math.Ceiling(-Z / (2 * A));

        /// <summary>
        /// Find the initial possible number of batches (N0) that can be scheduled based on given parameters.
        /// </summary>
        /// <param name="n">The number of demand (n), must be greater than zero (0).</param>
        /// <param name="sc">The setup time (t) value at the referenced stage (c) index.</param>
        /// <param name="Vc">The element of V array at the referenced stage (c) index.</param>
        /// <param name="Uc">The element of U array at the referenced stage (c) index.</param>
        /// <param name="Nmax1">The value returned by <see cref="FindNmax1(double, double, double)"/> function.</param>
        /// <param name="H">The value returned by <see cref="FindH(double, double, double, double)"/> function.</param>
        /// <param name="G">The value returned by <see cref="FindG(double, double, double)"/> function.</param>
        /// <returns>The initial possible number of batches (N0) that can be scheduled, as <see cref="int"/>-32 bit signed integer.</returns>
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

        /// <summary>
        /// Find the actual number of batches (N) that used to compute the current schedule.<br/>
        /// </summary>
        /// <param name="N0">The initial possible number of batches (N0).</param>
        /// <param name="Nmax">The highest possible number of batches (Nmax)</param>
        /// <returns>The minimum value between <paramref name="N0"/> and <paramref name="Nmax"/>.</returns>
        public static int FindN(int N0, int Nmax)
            => Math.Min(N0, Nmax);

        /// <summary>
        /// Find the batch sizes (Q) for every stages, the length of Q-vector is equal with the number of batches (<paramref name="N"/>).
        /// </summary>
        /// <param name="n">The number of demand (n), must be greater than zero (0).</param>
        /// <param name="sc">The setup time (s) at the referenced stage (<paramref name="G"/>), must be greater than zero (0).</param>
        /// <param name="G">The variable (G) used to compute the batch sizes (Q). From <see cref="FindG(double, double, double)"/> function.</param>
        /// <param name="N">The number of batches (N), must be greater than zero (0) and less than or equal with the 
        /// maximum possible number of batches.</param>
        /// <param name="throwError"><see langword="true"/> to throw <see cref="FFSException"/> if the calculation was invalid; 
        /// Otherwise, <see langword="false"/> to return <see langword="null"/> in that case.</param>
        /// <returns>Returns the <b>Q</b> vector as <see cref="double"/>-precision floating-point array that contains the size of each batches.</returns>
        /// <exception cref="FFSException">Thrown if the sum of all batch sizes (Q) is not equal to the total product demand (n), and <paramref name="throwError"/> is set to <see langword="true"/>.</exception>
        public static double[] FindQ(double n, double sc, double G, int N, bool throwError = true)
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
                if (!throwError) return null;
                throw new FFSException($"The sum of all batch size (Q={sumQ}) is not equal to the total product demand (n={n}). This is definitely bugs, please check the logic of \"FindQ\" function in the FFS algorithm class. ");
            }
            return Q;
        }

        /// <summary>
        /// Compute the scheduling matrices based on given parameters, and return the result as matrices.
        /// </summary>
        /// <param name="n">The number of demand (n).</param>
        /// <param name="d">The due date (d).</param>
        /// <param name="K">The number of stages (K).</param>
        /// <param name="M">The number of machines in every of stages.</param>
        /// <param name="t">The processing time (t) in every of stages.</param>
        /// <param name="s">The setup time (s) in every of stages.</param>
        /// <param name="Q">Retrieve the vector of batch sizes (Q).</param>
        /// <param name="Lm">Retrieve the length matrices (Lm) of each batches.</param>
        /// <param name="Bm">Retrieve the begining time matrices (Bm) of each batches.</param>
        /// <param name="Cm">Retrieve the completion time matrices (Cm) of each batches.</param>
        /// <param name="TF">Retrieve the flow time vector (F) of each stages.</param>
        /// <param name="TFa">Retrieve the total actual flow time of this schedule.</param>
        /// <param name="error">Retrieve <see langword="true"/> if the scheduling is not possible, or <see langword="false"/> if succeeds.</param>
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
            // We are no longer using "GanttPoint" again, since it just for debugging purpose.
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


        // There are three main functions that should be used to compute the scheduling.


        /// <summary>
        /// Compute the flexible flowshop scheduling (FFS) based on given <paramref name="p"/> parameters, and return the summary as <see cref="FFSSummary"/> instance.
        /// </summary>
        /// <param name="p">The <see cref="FFSParameter"/> instance that contains the parameters used to compute the flexible flowshop scheduling (FFS) algorithm, cannot be <see langword="null"/>.</param>
        /// <returns>An instance of the <see cref="FFSSummary"/> class that contains the summary of the computed flexible flowshop scheduling (FFS) algorithm based on given <paramref name="p"/> parameters.</returns>
        public static FFSSummary Compute(FFSParameter p)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            // 0. First we need to unpack the parameters.
            (var n, var d, var K, var M, var t, var s) = p;

            // 1. Then we need to compute the common scheduling variables.
            var U = FindU(K, M, t);
            var V = FindV(K, M, t);
            var T = FindT(K, M, t, s);
            var theta = FindTheta(T);

            // 2. We will find the index of the referenced stages for this schedule, notated as c.
            var c = FindC(n, d, K, M, t, s, U, V);
            var G = FindG(U[c], M[c], t[c]);
            var H = FindH(G, V[c], U[c], s[c]);
            var Z = FindZ(n, d, M[c], t[c], s[c], U[c], V[c], theta, G);
            var A = FindA(s[c], G, V[c], U[c]);

            // 3. Now we will calculate the maximum possible batches (Nmax) that can be scheduled.
            var Nmax1 = FindNmax1(n, G, s[c]);
            var Nmax2 = FindNmax2(Z, A);
            var Nmax = Math.Min(Nmax1, Nmax2);

            // 4. In case of the schedule is impossible to be computed, we will return the error summary.
            if (Nmax <= 0)
            {
                goto error;
            }
            var N0 = FindN0(n, s[c], V[c], U[c], Nmax1, H, G);
            var N = FindN(N0, Nmax);

            // 5. Next check, same with the above, but with N0
            if (N <= 0)
            {
                goto error;
            }

            // 6. Compute the batch sizes (Q).
            var Q = FindQ(n, s[c], G, N, throwError: false);

            // 7. If the batch sizes (Q) is invalid, then we will return the error summary.
            if (Q is null)
            {
                goto error;
            }

            // 8. Finally, we can compute the schedule.
            Schedule(n, d, K, M, t, s, Q, out var Lm, out var Bm, out var Cm, out var F, out var TFa, out var error);

            // 9. Stop the stopwatch.
            sw.Stop();

            // 10. Return the summary of the computed scheduling parameters.
            return new FFSSummary
            {
                Error = error,
                U = U,
                V = V,
                T = T,
                W = FindW(d, K, M, t, s, U, V),
                Theta = theta,
                IndexC = c,
                G = G,
                H = H,
                Z = Z,
                N0 = N0,
                Nmax1 = Nmax1,
                Nmax2 = Nmax2,
                Nmax = Nmax,
                N = N,
                Q = Q,
                Lm = Lm,
                Bm = Bm,
                Cm = Cm,
                F = F,
                TFa = TFa,
                Date = DateTime.Now,
                Params = p.Clone(),
                Time = sw.Elapsed
            };

        error:
            // If the codes reach this point, that means the schedule is impossible to be computed.
            sw.Stop();
            return new FFSSummary
            {
                Error = true,
                U = U,
                V = V,
                T = T,
                W = Empty.DoubleArray,
                Theta = theta,
                IndexC = c,
                G = G,
                H = H,
                Z = Z,
                N0 = 0,
                Nmax1 = Nmax1,
                Nmax2 = Nmax2,
                Nmax = Nmax,
                N = 0,
                Q = Empty.DoubleArray,
                Lm = Empty.DoubleJagged,
                Bm = Empty.DoubleJagged,
                Cm = Empty.DoubleJagged,
                F = Empty.DoubleArray,
                TFa = 0,
                Date = DateTime.Now,
                Params = p.Clone(),
                Time = sw.Elapsed,
            };
        }

        /// <summary>
        /// Enumerate all possible schedules based on given <paramref name="p"/> parameters, and return the best schedule summary as <see cref="FFSSummary"/> instance.
        /// </summary>
        /// <param name="p">The <see cref="FFSParameter"/> instance that contains the parameters used to compute the flexible flowshop scheduling (FFS) algorithm, cannot be <see langword="null"/>.</param>
        /// <param name="allResults">Retrieve all of the computed schedule summaries from every possible "c" (referenced stage) and "N" (number of batches) combinations, except the errors.</param>
        /// <returns>
        /// The best schedule summary as <see cref="FFSSummary"/> instance that contains the lowest total actual flow time (TFa) value from all of the computed schedules based on given <paramref name="p"/> parameters.<br/>
        /// The return value will be <see langword="null"/> if the given parameters <paramref name="p"/> is cannot computed.
        /// </returns>
        public static FFSSummary Enumerate(FFSParameter p, out FFSSummary[] allResults)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            // 0. First we need to unpack the parameters.
            (var n, var d, var K, var M, var t, var s) = p;

            // 1. Then we need to compute the common scheduling variables.
            var U = FindU(K, M, t);
            var V = FindV(K, M, t);
            var T = FindT(K, M, t, s);
            var theta = FindTheta(T);

            // 2. The variable "best" here is used to store the schedule with 
            //    lowest total actual flow time (TFa) and of course it is not error.
            FFSSummary best = null;
            //    The "bag" here is used to store all summaries from every "c" and "N" that included
            //    in the competition.
            var bag = new List<FFSSummary>();

            // 3. Here is the enumeration method, we will enumerate all possible "c" (referenced stage)
            //    also we will enumerate all possible N, from N = 1 to Nmax.
            for (var c = 0; c < K; c++)
            {
                // 4. We will use the iterated "c" here as referenced stage index.
                var G = FindG(U[c], M[c], t[c]);
                var H = FindH(G, V[c], U[c], s[c]);
                var Z = FindZ(n, d, M[c], t[c], s[c], U[c], V[c], theta, G);
                var A = FindA(s[c], G, V[c], U[c]);

                // 5. Now we will calculate the maximum possible batches (Nmax) that can be scheduled.
                var Nmax1 = FindNmax1(n, G, s[c]);
                var Nmax2 = FindNmax2(Z, A);
                var Nmax = Math.Min(Nmax1, Nmax2);


                // 6. In case of the schedule is impossible to be computed,
                //    we will skip this stage index.
                if (Nmax <= 0)
                {
                    continue;
                }
                // 7. No need to find "N0" and "N", since they are enumerated.
                for (var N = 1; N <= Nmax; N++)
                {
                    // 8. Compute the batch sizes (Q).
                    var Q = FindQ(n, s[c], G, N, throwError: false);

                    // 9. If the sum "Q" is not equal to demand (n), that is mean 
                    //    error. It is often indicated wrong parameters for this "N".
                    //    We will skip this "N" in that case.
                    if (Q is null)
                    {
                        continue;
                    }

                    // 10. Now schedule the parameters using calculated "Q" values.
                    Schedule(n, d, K, M, t, s, Q, out var Lm, out var Bm, out var Cm, out var F, out var TFa, out var error);

                    // 11. If the schedule is not possible, most often caused by negative begining time is found, then
                    //     we will skip this "N", so it is not included in competition.
                    if (error)
                    {
                        continue;
                    }
                    // Create a summary for this result.
                    var next = new FFSSummary
                    {
                        Error = error,
                        U = U,
                        V = V,
                        T = T,
                        W = FindW(d, K, M, t, s, U, V),
                        Theta = theta,
                        IndexC = c,
                        G = G,
                        H = H,
                        Z = Z,
                        N0 = N,
                        Nmax1 = Nmax1,
                        Nmax2 = Nmax2,
                        Nmax = Nmax,
                        N = N,
                        Q = Q,
                        Lm = Lm,
                        Bm = Bm,
                        Cm = Cm,
                        F = F,
                        TFa = TFa,
                        Date = DateTime.Now,
                        Params = p.Clone(),
                        Time = sw.Elapsed
                    };
                    // Put it in the bag.
                    bag.Add(next);

                    // 12. Compare the total actual flow time value for this "N", if it is the best (lowest TFa)
                    //     then we will use that as the best schedule.
                    if (best is null || best.TFa > TFa)
                    {
                        best = next;
                    }
                }
            }
            allResults = [.. bag];
            return best;
        }

        /// <summary>
        /// Compute the flexible flowshop scheduling (FFS) based on given parameters, and return the summary as <see cref="FFSSummary"/> instance.<br/>
        /// This function allow you to specify the custom referenced stage index (<paramref name="c"/>), batch numbers (N) and Nmax, also batch sizes (Q).
        /// </summary>
        /// <param name="p">The <see cref="FFSParameter"/> instance that contains the parameters used to compute the flexible flowshop scheduling (FFS) algorithm, cannot be <see langword="null"/>.</param>
        /// <param name="c">The index of the referenced stage (c) that used to compute the current schedule, must be ranged from 0 to K-1, where K is the number of stages in the flow shop.</param>
        /// <param name="Nmax">The maximum possible number of batches (Nmax) that can be scheduled, must be greater than zero (0) and greater than or equal with <paramref name="N"/>.</param>
        /// <param name="N">The number of batches (N) that used to compute the current schedule, must be greater than zero (0) and less than or equal with <paramref name="Nmax"/>.</param>
        /// <param name="Q">The vector of batch sizes (Q) that used to compute the current schedule, if it is <see langword="null"/> then the batch sizes (Q) will be calculated automatically based on given <paramref name="N"/> value.</param>
        /// <returns>The summary of the computed flexible flowshop scheduling (FFS) algorithm based on given parameters as <see cref="FFSSummary"/> instance.</returns>
        public static FFSSummary Calculate(FFSParameter p, int c, int Nmax, int N, double[] Q)
        {
            // Doing simple validation of the given parameters.
            if (c < 0 || c >= p.K)
            {
                throw new ArgumentOutOfRangeException(nameof(c), c, $"The index of referenced stage (c) must ranged from 0 to K-1, that is {p.K - 1}.");
            }
            if (N < 1 || N > Nmax)
            {
                throw new ArgumentOutOfRangeException(nameof(N), N, $"The number of batches must ranged from 1 to Nmax, that is {Nmax}.");
            }
            if (Q is not null && Q.Length != N)
            {
                throw new ArgumentOutOfRangeException(nameof(Q), Q, $"If the batch sizes (Q) is specified, then it must have length equal to the number of batches (N), which is {N}.");
            }

            // 1. First we need to unpack the parameters.
            (var n, var d, var K, var M, var t, var s) = p;

            var sw = System.Diagnostics.Stopwatch.StartNew();

            // 2. Then we need to compute the common scheduling variables.
            var U = FindU(K, M, t);
            var V = FindV(K, M, t);
            var T = FindT(K, M, t, s);
            var theta = FindTheta(T);
            var G = FindG(U[c], M[c], t[c]);
            var H = FindH(G, V[c], U[c], s[c]);
            var Z = FindZ(n, d, M[c], t[c], s[c], U[c], V[c], theta, G);

            // 3. If the "Q" is not specified, then we will calculate it.
            Q ??= FindQ(n, s[c], G, N, throwError: true);

            // 4. Since Nmax and N is already known, we will skip the calculation of Nmax and N.
            //    Just schedule the parameters.
            Schedule(n, d, K, M, t, s, Q, out var Lm, out var Bm, out var Cm, out var F, out var TFa, out var error);

            // 5. Create the summary, done.
            sw.Stop();
            return new FFSSummary
            {
                Error = error,
                U = U,
                V = V,
                T = T,
                W = FindW(d, K, M, t, s, U, V),
                Theta = theta,
                IndexC = c,
                G = G,
                H = H,
                Z = Z,
                N0 = N,
                Nmax1 = Nmax,
                Nmax2 = Nmax,
                Nmax = Nmax,
                N = N,
                Q = Q,
                Lm = Lm,
                Bm = Bm,
                Cm = Cm,
                F = F,
                TFa = TFa,
                Date = DateTime.Now,
                Params = p.Clone(),
                Time = sw.Elapsed,
            };
        }

        // those two functions are used to perform quick validation, purposed for random parameters generation.

        public static bool Validate(double n, double d, int K, int[] M, double[] t, double[] s, out int valueC,  out int valueN, out double valueB1, out double valueTFa)
        {
            if (K < 1) goto Error;
            var U = FindU(K, M, t);
            var V = FindV(K, M, t);
            var T = FindT(K, M, t, s);
            var theta = FindTheta(T);
            var c = FindC(n, d, K, M, t, s, U, V);
            var G = FindG(U[c], M[c], t[c]);
            var H = FindH(G, V[c], U[c], s[c]);
            var Z = FindZ(n, d, M[c], t[c], s[c], U[c], V[c], theta, G);
            var A = ((V[c] + 2 * G - U[c]) * s[c]) / (2 * G);
            var Nmax1 = FindNmax1(n, G, s[c]);
            var Nmax2 = FindNmax2(Z, A);
            var Nmax = Math.Min(Nmax1, Nmax2);
            var N0 = FindN0(n, s[c], V[c], U[c], Nmax1, H, G);
            var N = Math.Min(N0, Nmax);
            if (N < 1)
            {
                goto Error;
            }
            var Q = FindQ(n, s[c], G, N, throwError: false);
            if (Q is null)
            {
                goto Error;
            }
            FastCalc(n, d, K, M, t, s, Q, out var Bm, out var tfa, out var error);
            if (error)
            {
                goto Error;
            }
            valueC = c;
            valueN = N;
            valueB1 = Bm[N - 1][0];
            valueTFa = tfa;
            return true;
        Error:
            valueC = -1;
            valueN = 0;
            valueB1 = double.NaN;
            valueTFa = double.NaN;
            return false;
        }

        public static void FastCalc(double n, double d, int K, int[] M, double[] t, double[] s, double[] Q, out double[][] Bm, out double TFa, out bool error)
        {
            if (K < 1 || Q is null || Q.Length < 1)
            {
                Bm = Empty.DoubleJagged;
                TFa = 0;
                error = true;
                return;
            }
            var N = Q.Length;
            var L = new double[N][];
            var B = new double[N][];
            var F = new double[N];
            var sumTF = 0.0;
            for (var i = 0; i < L.Length; i++)
            {
                L[i] = new double[K];
                B[i] = new double[K];
            }
            var isError = false;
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
                            Lim = (double)((double)(L[i - 1][m] + s[m] + (t[m] / M[m]) * Qi));
                        }
                        else
                        {
                            Lim = (double)((double)(Math.Max(L[i][m + 1], L[i - 1][m] + s[m]) + (t[m] / M[m]) * Qi));
                        }
                    }
                    var Bim = d - Lim;
                    if (!isError && (Bim < 0 || double.IsNaN(Bim) || double.IsInfinity(Bim))) isError = true;
                    L[i][m] = Lim;
                    B[i][m] = Bim;
                    F[i] = i == 0 ? Lim * Qi : (d - Bim) * Qi;
                }
                sumTF += F[i];
            }
            Bm = B;
            TFa = sumTF;
            error = isError;
        }
    }
}