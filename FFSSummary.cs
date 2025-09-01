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
    using System.Text;

    /// <summary>
    /// Represents the summary of the flexible flowshop scheduling (FFS) based on specified parameters.
    /// </summary>
    public sealed partial class FFSSummary
    {
        /// <summary>
        /// The parameters that used in the current schedule. This parameter must be a copy of the original parameter that used to compute this summary.
        /// </summary>
        public FFSParameter Params;

        /// <summary>
        /// The date and time that captured when the current flexible flowshop scheduling (FFS) summary is created.
        /// </summary>
        public DateTime Date;

        /// <summary>
        /// The elapsed time required to compute this flexible flowshop scheduling (FFS) summary.
        /// </summary>
        public TimeSpan Time;

        /// <summary>
        /// Indicating whether or not the computed scheduling parameters is resulting summary error (non-computable parameters).
        /// </summary>
        public bool Error;

        public double[] U;

        public double[] V;

        public double[] T;

        public double[] W;

        public double Theta;

        /// <summary>
        /// The index of referenced stage (zero based number) that used to compute the current flexible flowshop scheduling (FFS) summary.
        /// </summary>
        public int IndexC;

        public double G;

        public double H;

        public double Z;

        public int N0;

        public int Nmax1;

        public int Nmax2;

        /// <summary>
        /// The maximum possible number of batches (Nmax) that can be computed in the current schedule based on specified parameters.
        /// </summary>
        public int Nmax;

        /// <summary>
        /// The actual number of batches (N) that used to compute the current flexible flowshop scheduling (FFS) summary.
        /// </summary>
        public int N;

        /// <summary>
        /// The size of each batches (Q) in the current flexible flowshop scheduling (FFS).
        /// </summary>
        public double[] Q;

        /// <summary>
        /// The begining time (B) of each batches (N) in every stages (K), formatted as matrices.
        /// </summary>
        public double[][] Bm;

        /// <summary>
        /// The completion time (C) of each batches (N) in every stages (K), formatted as matrices.
        /// </summary>
        public double[][] Cm;

        /// <summary>
        /// The length (L) of each batches (N) in every stages (K), formatted as matrices.
        /// </summary>
        public double[][] Lm;

        /// <summary>
        /// Represents the flow time value (F) from each stages, formatted as vector.
        /// </summary>
        public double[] F;

        /// <summary>
        /// The total actual flow time (TFa) from all stages, which is the sum of all flow time (F) values.
        /// </summary>
        public double TFa;

        /// <summary>
        /// The left most begining time, extracted from <see cref="Bm"/> matrix.
        /// </summary>
        public double B1 => this.Bm is double[][] B && B.Length <= this.N && B[this.N - 1] is double[] array && array.Length != 0 ? array[0] : double.NaN;

        /// <summary>
        /// The percentage (%) of the timeline (from 0 to due date) that used by this schedule, 100% mean all timeline are used.<br/>
        /// This property will be <see cref="double.NaN"/> if the <see cref="Params"/> is not defined, or if the <see cref="B1"/> is <see cref="double.NaN"/>.
        /// </summary>
        public double Uses
        {
            get
            {
                if (this.Params is not FFSParameter p) return double.NaN;
                var d = p.d;
                if (d <= 0) return double.NaN;
                var B1 = this.B1;
                if (double.IsNaN(B1)) return double.NaN;
                return (1 - (B1 / d)) * 100;
            }
        }

        /// <summary>
        /// Prints the current <see cref="FFSSummary"/> information into a <see cref="String"/> object.
        /// </summary>
        /// <returns>A <see cref="String"/> that represents the current <see cref="FFSSummary"/> information.</returns>
        public override string ToString()
        {
            var buffer = new StringBuilder();
            Formatting.FormatUtils.FormatClass(this, buffer, true, Formatting.PrintFormat.Default, 4);
            return buffer.ToString();
        }
    }
}