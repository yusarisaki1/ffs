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

    /// <summary>
    /// Represents an error exception class that thrown during processing the flexible flowshop scheduling (FFS) algorithm.
    /// </summary>
    public partial class FFSException : Exception
    {
        private const string DefaultMessage = "Unexpected error is occured during processing the flexible flowshop scheduling (FFS) algorithm.";

        private static string FormatMessage(string message, Exception innerException)
        {
            if (message is null || message.Length == 0)
            {
                if (innerException is not null)
                {
                    return $"{DefaultMessage}{Environment.NewLine} Error: ({innerException.GetType().Name}) {innerException.Message}";
                }
                return DefaultMessage;
            }
            return message;
        }

        public FFSException() 
            : base("Unexpected error is occured during processing the flexible flowshop scheduling (FFS) algorithm.") { }

        public FFSException(string message)
            : base(FormatMessage(message, null), null) { }

        public FFSException(string message, Exception innerException)
            : base(FormatMessage(message, innerException), innerException) { }
    }
}
