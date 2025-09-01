// ------------------------------------------------------------
//
// This file is the part of helper functions used for formatting
// the schedules. -rzq-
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
namespace FFS.Formatting
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Runtime.CompilerServices;
    using System.Text;

    public static partial class FormatUtils
    {
        private static partial class IndentCache
        {
            public static readonly Dictionary<int, string> Collection;

            static IndentCache() => Collection = new(0x10);
        }

        public static string GetIndent(int indent)
        {
            if (indent < 1) return "";
            if (IndentCache.Collection.TryGetValue(indent, out var cached)) return cached;
            IndentCache.Collection[indent] = cached = new string(' ', indent);
            return cached;
        }

        public static void FormatArray(StringBuilder output, PrintFormat format, double[] array)
        {
            if (array is null)
            {
                output.Append("null");
                return;
            }
            var flags = format.FormatFlags_;
            if ((flags & PrintStates.VectorOpen) != 0)
            {
                if ((flags & PrintStates.VectorOpen1) != 0) output.Append(format.VectorOpen_[0]);
                else output.Append(format.VectorOpen_);
            }
            if (array.Length != 0)
            {
                var fformat = (flags & PrintStates.FloatFormat) == 0 ? null : format.FloatFormat_;
                var provider = format.CultureInfo;
                var delimiter = format.VectorSplits_;
                char splitter;
                if ((flags & PrintStates.VectorSplits) == 0)
                {
                    splitter = ' ';
                    flags |= PrintStates.VectorSplits1;
                }
                else
                {
                    splitter = delimiter[0];
                }
                int i, digits = format.DefaultDigits_;
                if ((flags & PrintStates.VectorAligns) != 0)
                {
                    var strings = new string[array.Length];
                    string display;
                    int length, longest = 0;
                    double value;
                    for (i = 0; i < array.Length; i++)
                    {
                        value = (flags & PrintStates.DefaultDigits) != 0 ? Math.Round(array[i], digits, MidpointRounding.AwayFromZero) : array[i];
                        length = (display = value.ToString(fformat, provider)).Length;
                        if (longest < length) longest = length;
                        strings[i] = display;
                    }
                    if ((flags & PrintStates.MatrixAlignR) != 0)
                    {
                        for (i = 0; i < strings.Length; i++)
                        {
                            if (i != 0) _ = (flags & PrintStates.VectorSplits1) != 0 ? output.Append(splitter) : output.Append(delimiter);
                            output.Append(strings[i].PadLeft(longest));
                        }
                    }
                    else
                    {
                        for (i = 0; i < strings.Length; i++)
                        {
                            if (i != 0) _ = (flags & PrintStates.VectorSplits1) != 0 ? output.Append(splitter) : output.Append(delimiter);
                            output.Append(strings[i].PadRight(longest));
                        }
                    }
                }
                else
                {
                    if ((flags & PrintStates.DefaultDigits) != 0)
                    {
                        for (i = 0; i < array.Length; i++)
                        {
                            if (i != 0) _ = (flags & PrintStates.VectorSplits1) != 0 ? output.Append(splitter) : output.Append(delimiter);
                            var rounded = Math.Round(array[i], digits, MidpointRounding.AwayFromZero);
                            output.Append(rounded.ToString(fformat, provider));
                        }
                    }
                    else
                    {
                        for (i = 0; i < array.Length; i++)
                        {
                            if (i != 0) _ = (flags & PrintStates.VectorSplits1) != 0 ? output.Append(splitter) : output.Append(delimiter);
                            output.Append(array[i].ToString(fformat, provider));
                        }
                    }
                }
            }
            if ((flags & PrintStates.VectorClose) != 0)
            {
                if ((flags & PrintStates.VectorClose1) != 0) output.Append(format.VectorClose_[0]);
                else output.Append(format.VectorClose_);
            }
        }

        public static void FormatArray(StringBuilder output, PrintFormat format, int[] array)
        {
            if (array is null)
            {
                output.Append("null");
                return;
            }
            var flags = format.FormatFlags_;
            if ((flags & PrintStates.VectorOpen) != 0)
            {
                if ((flags & PrintStates.VectorOpen1) != 0) output.Append(format.VectorOpen_[0]);
                else output.Append(format.VectorOpen_);
            }
            if (array.Length != 0)
            {
                var iformat = (flags & PrintStates.Int32Format) == 0 ? null : format.Int32Format_;
                var provider = format.CultureInfo;
                var delimiter = format.VectorSplits_;
                char splitter;
                if ((flags & PrintStates.VectorSplits) == 0)
                {
                    splitter = ' ';
                    flags |= PrintStates.VectorSplits1;
                }
                else
                {
                    splitter = delimiter[0];
                }
                int i;
                if ((flags & PrintStates.VectorAligns) != 0)
                {
                    var strings = new string[array.Length];
                    string display;
                    int length, longest = 0;
                    for (i = 0; i < array.Length; i++)
                    {
                        length = (display = array[i].ToString(iformat, provider)).Length;
                        if (longest < length) longest = length;
                        strings[i] = display;
                    }
                    if ((flags & PrintStates.MatrixAlignR) != 0)
                    {
                        for (i = 0; i < strings.Length; i++)
                        {
                            if (i != 0) _ = (flags & PrintStates.VectorSplits1) != 0 ? output.Append(splitter) : output.Append(delimiter);
                            output.Append(strings[i].PadLeft(longest));
                        }
                    }
                    else
                    {
                        for (i = 0; i < strings.Length; i++)
                        {
                            if (i != 0) _ = (flags & PrintStates.VectorSplits1) != 0 ? output.Append(splitter) : output.Append(delimiter);
                            output.Append(strings[i].PadRight(longest));
                        }
                    }
                }
                else
                {
                    for (i = 0; i < array.Length; i++)
                    {
                        if (i != 0) _ = (flags & PrintStates.VectorSplits1) != 0 ? output.Append(splitter) : output.Append(delimiter);
                        output.Append(array[i].ToString(iformat, provider));
                    }
                }
            }
            if ((flags & PrintStates.VectorClose) != 0)
            {
                if ((flags & PrintStates.VectorClose1) != 0) output.Append(format.VectorClose_[0]);
                else output.Append(format.VectorClose_);
            }
        }

        public static void FormatMatrix(StringBuilder output, PrintFormat format, int indent, double[][] matrix)
        {
            if (matrix is null)
            {
                output.Append("null");
                return;
            }
            if (matrix.Length == 0) return;
            var flags = format.FormatFlags_;
            var prefix = indent < 1 ? null : GetIndent(indent);
            var fformat = (flags & PrintStates.FloatFormat) == 0 ? null : format.FloatFormat_;
            var provider = format.CultureInfo;
            var delimiter = format.MatrixSplits_;
            int i, j;
            char splitter;
            if ((flags & PrintStates.MatrixSplits1) == 0)
            {
                splitter = ' ';
                flags |= PrintStates.MatrixSplits1;
            }
            else
            {
                splitter = delimiter[0];
            }
            var digits = format.DefaultDigits_;
            var opening = format.MatrixOpen_;
            var closing = format.MatrixClose_;
            if ((flags & PrintStates.MatrixAligns) != 0)
            {
                var strings = new string[matrix.Length][];
                string display;
                int length, longest = 0;
                for (i = 0; i < matrix.Length; i++)
                {
                    var from = matrix[i];
                    if (from is null || from.Length == 0)
                    {
                        strings[i] = [];
                        continue;
                    }
                    var dest = new string[from.Length];
                    for (j = 0; j < from.Length; j++)
                    {
                        var value = (flags & PrintStates.DefaultDigits) != 0 ? Math.Round(from[j], digits, MidpointRounding.AwayFromZero) : from[j];
                        length = (display = value.ToString(fformat, provider)).Length;
                        if (longest < length) longest = length;
                        dest[j] = display;
                    }
                    strings[i] = dest;
                }
                for (i = 0; i < strings.Length; i++)
                {
                    if (i != 0)
                    {
                        output.AppendLine().Append(prefix);
                        if ((flags & PrintStates.MatrixOpen) != 0) _ = (flags & PrintStates.MatrixOpen1) != 0 ? output.Append(opening[0]) : output.Append(opening);
                    }
                    var nodes = strings[i];
                    if (nodes is not null && nodes.Length != 0)
                    {
                        if ((flags & PrintStates.MatrixAlignR) != 0)
                        {
                            for (j = 0; j < nodes.Length; j++)
                            {
                                if (j != 0) _ = (flags & PrintStates.MatrixSplits1) != 0 ? output.Append(splitter) : output.Append(delimiter);
                                output.Append(nodes[j].PadLeft(longest));
                            }
                        }
                        else
                        {
                            for (j = 0; j < nodes.Length; j++)
                            {
                                if (j != 0) _ = (flags & PrintStates.MatrixSplits1) != 0 ? output.Append(splitter) : output.Append(delimiter);
                                output.Append(nodes[j].PadRight(longest));
                            }
                        }
                    }
                    if ((flags & PrintStates.MatrixClose) != 0)
                    {
                        _ = (flags & PrintStates.MatrixClose1) != 0 ? output.Append(closing[0]) : output.Append(closing);
                    }
                }
            }
            else
            {
                for (i = 0; i < matrix.Length; i++)
                {
                    if (i != 0)
                    {
                        output.AppendLine().Append(prefix);
                        if ((flags & PrintStates.MatrixOpen) != 0) _ = (flags & PrintStates.MatrixOpen1) != 0 ? output.Append(opening[0]) : output.Append(opening);
                    }
                    var nodes = matrix[i];
                    if (nodes is not null && nodes.Length != 0)
                    {
                        if ((flags & PrintStates.DefaultDigits) != 0)
                        {
                            for (j = 0; j < nodes.Length; j++)
                            {
                                if (j != 0) _ = (flags & PrintStates.MatrixSplits1) != 0 ? output.Append(splitter) : output.Append(delimiter);
                                var rounded = Math.Round(nodes[j], digits, MidpointRounding.AwayFromZero);
                                output.Append(rounded.ToString(fformat, provider));
                            }
                        }
                        else
                        {
                            for (j = 0; j < nodes.Length; j++)
                            {
                                if (j != 0) _ = (flags & PrintStates.MatrixSplits1) != 0 ? output.Append(splitter) : output.Append(delimiter);
                                output.Append(nodes[j].ToString(fformat, provider));
                            }
                        }
                    }
                    if ((flags & PrintStates.MatrixClose) != 0)
                    {
                        _ = (flags & PrintStates.MatrixClose1) != 0 ? output.Append(closing[0]) : output.Append(closing);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static StringBuilder Append(this StringBuilder builder, double value, PrintFormat format)
        {
            if (format is not null)
            {
                var flags = format.FormatFlags_;
                if ((flags & PrintStates.DefaultDigits) != 0)
                {
                    var rounded = Math.Round(value, format.DefaultDigits_, MidpointRounding.AwayFromZero);
                    return builder.Append(rounded.ToString(format.FloatFormat_, format.CultureInfo_));
                }
                return builder.Append(value.ToString(format.FloatFormat_, format.CultureInfo_));
            }
            return builder.Append(value.ToString(null, CultureInfo.InvariantCulture));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static StringBuilder Append(this StringBuilder builder, int value, PrintFormat format) => format is not null
            ? builder.Append(value.ToString(format.Int32Format_, format.CultureInfo_))
            : builder.Append(value.ToString(null, CultureInfo.InvariantCulture));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static StringBuilder Append(this StringBuilder builder, int[] array)
            => Append(builder, array, PrintFormat.Default);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static StringBuilder Append(this StringBuilder builder, int[] array, PrintFormat format)
        {
            FormatArray(builder, format, array);
            return builder;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static StringBuilder Append(this StringBuilder builder, double[] array)
            => Append(builder, array, PrintFormat.Default);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static StringBuilder Append(this StringBuilder builder, double[] array, PrintFormat format)
        {
            FormatArray(builder, format, array);
            return builder;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static StringBuilder Append(this StringBuilder builder, double[][] arrays)
            => Append(builder, arrays, 0, PrintFormat.Default);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static StringBuilder Append(this StringBuilder builder, double[][] arrays, int indent)
            => Append(builder, arrays, indent, PrintFormat.Default);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static StringBuilder Append(this StringBuilder builder, double[][] arrays, int indent, PrintFormat format)
        {
            FormatMatrix(builder, format, indent, arrays);
            return builder;
        }

        public static void FormatClass(FFSSummary self, StringBuilder output, bool details, PrintFormat format, int indent)
        {
            var prefix = indent < 1 ? null : GetIndent(indent);
            if (!details)
            {
                output
                    .Append(prefix).Append(" {{ ")
                    .Append("Info = ").Append(self.Error ? "Error" : "Valid")
                    .Append(", Nmax = ").Append(self.Nmax, format)
                    .Append(", N0   = ").Append(self.N0, format)
                    .Append(", N    = ").Append(self.N, format)
                    .Append(", TFa  = ").Append(self.TFa, format)
                    .Append(" }}");
                return;
            }
            output
                .Append(prefix).Append("State: ").Append(self.Error ? "Error" : "Valid").AppendLine()
                .Append(prefix).Append("Date : ").Append(self.Date.ToString(format.DateFormat_, format.CultureInfo)).AppendLine()
                .Append(prefix).Append("Time : ").Append(self.Time.ToString(null, format.CultureInfo)).AppendLine();
            if (self.Params is FFSParameter parameters)
            {
                (var n, var d, var K, var M, var t, var s) = parameters;
                output
                    .Append(prefix).Append("Uses : ").Append(self.Uses, format).Append("% of timeline (").Append(self.B1, format).Append("..").Append(parameters.d, format).AppendLine(")")
                    .Append(prefix).Append("Span : ").Append(parameters.d - self.B1, format).AppendLine()
                    .Append(prefix).Append("n    : ").Append(n, format).AppendLine()
                    .Append(prefix).Append("d    : ").Append(d, format).AppendLine()
                    .Append(prefix).Append("K    : ").Append(K, format).AppendLine()
                    .Append(prefix).Append("M    : ").Append(M, format).AppendLine()
                    .Append(prefix).Append("t    : ").Append(t, format).AppendLine()
                    .Append(prefix).Append("s    : ").Append(s, format).AppendLine();
            }
            output
                .Append(prefix).Append("U    : ").Append(self.U, format).AppendLine()
                .Append(prefix).Append("V    : ").Append(self.V, format).AppendLine()
                .Append(prefix).Append("T    : ").Append(self.T, format).AppendLine()
                .Append(prefix).Append("W    : ").Append(self.W, format).AppendLine()
                .Append(prefix).Append("θ    : ").Append(self.Theta, format).AppendLine()
                .Append(prefix).Append("c    : ").Append(self.IndexC + 1, format).AppendLine()
                .Append(prefix).Append("G    : ").Append(self.G, format).AppendLine()
                .Append(prefix).Append("H    : ").Append(self.H, format).AppendLine()
                .Append(prefix).Append("Nmax1: ").Append(self.Nmax, format).AppendLine()
                .Append(prefix).Append("Nmax2: ").Append(self.Nmax, format).AppendLine()
                .Append(prefix).Append("Nmax : ").Append(self.Nmax, format).AppendLine()
                .Append(prefix).Append("Z    : ").Append(self.Z, format).AppendLine()
                .Append(prefix).Append("N0   : ").Append(self.N0, format).AppendLine()
                .Append(prefix).Append("N    : ").Append(self.N, format).AppendLine()
                .Append(prefix).Append("Q    : ").Append(self.Q, format).AppendLine()
                .Append(prefix).Append("B    : ").Append(self.Bm, indent + 7, format).AppendLine()
                .Append(prefix).Append("C    : ").Append(self.Cm, indent + 7, format).AppendLine()
                .Append(prefix).Append("L    : ").Append(self.Lm, indent + 7, format).AppendLine()
                .Append(prefix).Append("F    : ").Append(self.F, format).AppendLine()
                .Append(prefix).Append("TFa  : ").Append(self.TFa, format).AppendLine();
        }

        public static double Round(this double value)
        {
            var digits = Properties.Settings.Default.PrintRoundDigits;
            return digits >= 0 && digits <= 15 ? Math.Round(value, digits, MidpointRounding.AwayFromZero) : value;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double Round(this double value, int digits)
            => digits >= 0 && digits <= 15 ? Math.Round(value, digits, MidpointRounding.AwayFromZero) : value;

        public static string Print(this int[] array)
        {
            var sb = new StringBuilder();
            FormatArray(sb, PrintFormat.Default, array);
            return sb.ToString();
        }

        public static string Print(this double[] array)
        {
            var sb = new StringBuilder();
            FormatArray(sb, PrintFormat.Default, array);
            return sb.ToString();
        }
    }
}