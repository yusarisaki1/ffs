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
    using System.Diagnostics;
    using System.Drawing;

    /// <summary>
    /// Represents the set of parameter values for the flexible flowshop scheduling algorithm.
    /// </summary>
    public sealed partial class FFSParameter : ICloneable
    {
        /// <summary>
        /// The number of product demand (n) in the current scheduling period. The value should be positive number and cannot be zero.
        /// </summary>
        public double n;

        /// <summary>
        /// The due date (d) of the current scheduling period. The value should be positive number and cannot be zero.
        /// </summary>
        public double d;

        /// <summary>
        /// The number of stages (K) of the flow shop in the current schedule, the minimum stages for FFS algorithm is two (2).
        /// </summary>
        public int K;

        /// <summary>
        /// The number of machines (M) at each stage of the flow shop in the current schedule. 
        /// The length of the array should be equal to <see cref="K"/> number, and each value 
        /// should be a positive integer and cannot be zero.
        /// </summary>
        public int[] M;

        /// <summary>
        /// The processing time (p) of each product at each stage of the flow shop in the current schedule.
        /// The length of the array should be equal to <see cref="K"/> number, and each value should be 
        /// a positive number and cannot be zero.
        /// </summary>
        public double[] t;

        /// <summary>
        /// The setup time (s) of each product at each stage of the flow shop in the current schedule.
        /// The length of the array should be equal to <see cref="K"/> number, and each value should be 
        /// a positive number and cannot be zero.
        /// </summary>
        public double[] s;

        /// <summary>
        /// Creates a new instance of the <see cref="FFSParameter"/> class that is a copy of the current instance.
        /// </summary>
        /// <returns>The new instance of the <see cref="FFSParameter"/> class that is a copy of the current instance.</returns>
        public FFSParameter Clone() => new(this);

        /// <summary>
        /// Initializes a new empty (default) instance of the <see cref="FFSParameter"/> class.
        /// </summary>
        public FFSParameter() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="FFSParameter"/> class by copying the values from the specified <paramref name="source"/> parameter instance.
        /// </summary>
        /// <param name="source">
        /// The source instance of the <see cref="FFSParameter"/> class that used to copy the parameter values. If <see langword="null"/> then nothing will be copied.
        /// </param>
        public FFSParameter(FFSParameter source)
        {
            if (source is null) return;
            this.n = source.n;
            this.d = source.d;
            this.K = source.K;
            if (source.K <= 0)
            {
                this.M = [];
                this.t = [];
                this.s = [];
            }
            else
            {
                int[]
                    Mx = new int[source.K], My = source.M;
                double[]
                    tx = new double[Mx.Length], ty = source.t,
                    sx = new double[tx.Length], sy = source.s;
                for (var i = 0; i < Mx.Length; i++)
                {
                    Mx[i] = My[i];
                    tx[i] = ty[i];
                    sx[i] = sy[i];
                }
                this.M = Mx;
                this.t = tx;
                this.s = sx;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FFSParameter"/> class with the specified scheduling parameter values.
        /// </summary>
        /// <param name="n">The number of product demand (n) in the current scheduling period. The value should be positive number and cannot be zero.</param>
        /// <param name="d">The due date (d) of the current scheduling period. The value should be positive number and cannot be zero.</param>
        /// <param name="K">The number of stages (K) of the flow shop in the current schedule, the minimum stages for FFS algorithm is two (2).</param>
        /// <param name="M">The number of machines (M) at each stage of the flow shop in the current schedule.</param>
        /// <param name="t">The processing time (p) of each product at each stage of the flow shop in the current schedule.</param>
        /// <param name="s">The setup time (s) of each product at each stage of the flow shop in the current schedule.</param>
        public FFSParameter(double n, double d, int K, int[] M, double[] t, double[] s)
            => this.Initialize(n, d, K, M, t, s);

        /// <summary>
        /// Populate the current instance of <see cref="FFSParameter"/> class by copying the values from the specified <paramref name="source"/> parameter instance.
        /// </summary>
        /// <param name="source">The source instance of the <see cref="FFSParameter"/> class to copy the values. If <see langword="null"/> then reset the existing parameters.</param>
        public void Populate(FFSParameter source)
        {
            if (source is null)
            {
                this.n = 0;
                this.d = 0;
                this.K = 0;
                this.M = [];
                this.t = [];
                this.s = [];
                return;
            }
            this.n = source.n;
            this.d = source.d;
            this.K = source.K;
            if (source.K <= 0)
            {
                this.M = [];
                this.t = [];
                this.s = [];
            }
            else
            {
                int[]
                    Mx = new int[source.K], My = source.M;
                double[]
                    tx = new double[M.Length], ty = source.t,
                    sx = new double[t.Length], sy = source.s;
                for (var i = 0; i < Mx.Length; i++)
                {
                    Mx[i] = My[i];
                    tx[i] = ty[i];
                    sx[i] = sy[i];
                }
                this.M = Mx;
                this.t = tx;
                this.s = sx;
            }
        }

        /// <summary>
        /// Populate the current instance of the <see cref="FFSParameter"/> class with the specified scheduling parameter values.
        /// </summary>
        /// <param name="n">The number of product demand (n) in the current scheduling period. The value should be positive number and cannot be zero.</param>
        /// <param name="d">The due date (d) of the current scheduling period. The value should be positive number and cannot be zero.</param>
        /// <param name="K">The number of stages (K) of the flow shop in the current schedule, the minimum stages for FFS algorithm is two (2).</param>
        /// <param name="M">The number of machines (M) at each stage of the flow shop in the current schedule.</param>
        /// <param name="t">The processing time (p) of each product at each stage of the flow shop in the current schedule.</param>
        /// <param name="s">The setup time (s) of each product at each stage of the flow shop in the current schedule.</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if at least one of parameter is not satisfy the requirements.</exception>
        public void Initialize(double n, double d, int K, int[] M, double[] t, double[] s)
        {
            if (n <= 0 || double.IsNaN(n) || double.IsInfinity(n))
            {
                throw new ArgumentOutOfRangeException(nameof(n), n, "The number of product demand (n) should be a positive number and cannot be zero, NaN, or infinite number.");
            }
            if (d <= 0 || double.IsNaN(d) || double.IsInfinity(d))
            {
                throw new ArgumentOutOfRangeException(nameof(d), d, "The due date (d) should be a positive number and cannot be zero, NaN, or infinite number.");
            }
            if (K < 2)
            {
                throw new ArgumentOutOfRangeException(nameof(K), K, "The number of stages (K) should be an integer and cannot be less than two (2).");
            }
            if (M is null || M.Length != K)
            {
                throw new ArgumentOutOfRangeException(nameof(M), M, "The number of machines for each stages in this schedule is cannot be null also the length must equal to the number of stages (K).");
            }
            if (t is null || t.Length != K)
            {
                throw new ArgumentOutOfRangeException(nameof(t), t, "The processing time (t) of each stages in this schedule is cannot be null also the length must equal to the number of stages (K).");
            }
            if (s is null || s.Length != K)
            {
                throw new ArgumentOutOfRangeException(nameof(s), s, "The setup time (s) of each stages in this schedule is cannot be null also the length must equal to the number of stages (K).");
            }
            for (var i = 0; i < M.Length; i++)
            {
                var value = t[i];
                if (value <= 0 || double.IsNaN(value) || double.IsInfinity(value))
                {
                    throw new ArgumentOutOfRangeException($"{nameof(s)}[{i}]", value, "Every of processing time (t) value should be a positive number and cannot be zero, NaN, or infinite number.");
                }
                if ((value = s[i]) <= 0 || double.IsNaN(value) || double.IsInfinity(value))
                {
                    throw new ArgumentOutOfRangeException($"{nameof(s)}[{i}]", value, "Every of setup time (s) value should be a positive number and cannot be zero, NaN, or infinite number.");
                }
                if ((value = M[i]) <= 0)
                {
                    throw new ArgumentOutOfRangeException($"{nameof(M)}[{i}]", value, "Every of number of machines (M) value should be a positive number and cannot be zero, or negative.");
                }
            }
            this.n = n;
            this.d = d;
            this.K = K;
            this.M = M;
            this.t = t;
            this.s = s;
        }

        /// <summary>
        /// Deconstruct the current instance of the <see cref="FFSParameter"/> class into its individual parameter values.
        /// </summary>
        /// <param name="n">The number of product demand (n) in the current scheduling period.</param>
        /// <param name="d">The due date (d) of the current scheduling period.</param>
        /// <param name="K">The number of stages (K) of the flow shop in the current schedule.</param>
        /// <param name="M">The number of machines (M) at each stage of the flow shop in the current schedule.</param>
        /// <param name="t">The processing time (p) of each product at each stage of the flow shop in the current schedule.</param>
        /// <param name="s">The setup time (s) of each product at each stage of the flow shop in the current schedule.</param>
        public void Deconstruct(out double n, out double d, out int K, out int[] M, out double[] t, out double[] s)
        {
            n = this.n;
            d = this.d;
            K = this.K;
            M = this.M;
            t = this.t;
            s = this.s;
        }

        object ICloneable.Clone() => this.Clone();

        public void Random() => this.Random(-1);

        public void Random(int K)
        {
            const Int32 MAX_ATTEMPT = 10000;
            var rand = new Random(Guid.NewGuid().GetHashCode());
            if (K <= 0)
            {
                K = rand.Next(2, 10);
            }
            var M = new int[K];
            var t = new double[K];
            var s = new double[K];
            var attempt = 0;
            while (true)
            {
                for (var i = 0; i < M.Length; i++)
                {
                    M[i] = rand.Next(2, 10);
                    t[i] = Math.Round(NextValue(rand, 0.5, 3), 2, MidpointRounding.AwayFromZero);
                    s[i] = Math.Round(NextValue(rand, 0.5, 4), 2, MidpointRounding.AwayFromZero);
                }
                double maxT = 0, maxS = 0;
                for (var i = 0; i < K; i++)
                {
                    var next = t[i];
                    if (maxT < next) maxT = next;
                    next = s[i];
                    if (maxS < next) maxS = next;
                }
                var n = rand.Next(10, 100);
                var d = Math.Ceiling(n * maxT * maxS * rand.Next(15, 30));
                if(FFSAlgorithm.Validate(n, d, K, M, t, s, out _, out _, out var B1, out _))
                {
                    var diff = (1 - (B1 / d)) * 100;
                    var last_attempt = attempt;
                    while (diff < 90 && d >= 1)
                    {
                        d -= 0.5;
                        if (++attempt > MAX_ATTEMPT)
                        {
                            break;
                        }
                        if(!FFSAlgorithm.Validate(n, d, K, M, t, s, out _, out _, out B1, out _))
                        {
                            d++;
                            break;
                        }
                        diff = (1 - (B1 / d)) * 100;
                        if(diff >= 90)
                        {
                            this.n = n;
                            this.d = d;
                            this.K = K;
                            this.M = M;
                            this.t = t;
                            this.s = s;
                            return;
                        }
                    }
                    attempt = last_attempt;
                    
                }
            }
            


        }


        private static double NextValue(Random rnd, double min, double max) 
            => min + (rnd.NextDouble() * (max - min));
    }
}
