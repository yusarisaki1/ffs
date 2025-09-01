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

    /// <summary>
    /// The bitwise flags that indicating the availability settings specified through <see cref="PrintFormat"/> class.
    /// </summary>
    [Flags]
    public enum PrintStates
    {
        None = 0x0,
        /// <summary>
        /// Indicating the <see cref="PrintFormat.VectorOpen"/> is specified.
        /// </summary>
        VectorOpen = 0x1,
        VectorOpen1 = 0x2,
        VectorClose = 0x4,
        VectorClose1 = 0x8,
        VectorSplits = 0x10,
        VectorSplits1 = 0x20,
        VectorAlignR = 0x40,
        VectorAlignL = 0x80,
        VectorAligns = VectorAlignR | VectorAlignL,
        DefaultDigits = 0x100,
        FloatFormat = 0x200,
        Int32Format = 0x400,
        MatrixOpen = 0x800,
        MatrixOpen1 = 0x1000,
        MatrixClose = 0x2000,
        MatrixClose1 = 0x4000,
        MatrixSplits = 0x8000,
        MatrixSplits1 = 0x10000,
        MatrixAlignR = 0x20000,
        MatrixAlignL = 0x40000,
        MatrixAligns = MatrixAlignR | MatrixAlignL,
        DateFormat = 0x80000
    }
}