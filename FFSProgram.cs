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
    using FFS.Formatting;

    /// <summary>
    /// The console program to test the algorithm.
    /// </summary>
    public static partial class FFSProgram
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        public static int Main()
        {
            /*
             * To test the algorithm, you need to specify the parameter first.
             * The call the one of the following static functions on the FFSAlgorithm class:
             * 
             * 1. FFSAlgorithm.Compute => Pure heuristic algorithm computation.
             * 2. FFSAlgorithm.Enumerate => Fully enumerated semi-heuristic algorithm.
             * 3. FFSAlgorithm.Calculate => Custom heuristic algorithm computation.
             * 
             */

            var parameters = new FFSParameter
            (
                // specify the demand (n).
                n: 11,
                // specify the due date (d).
                d: 36,
                // specify the number of stages (K).
                K: 4,
                // specify the count of machines (M) in every stages.
                M: [4, 3, 3, 2],
                // specify the processing time (t) in every stages.
                t: [0.5, 2, 0.5, 1],
                // specify the setup time (s) in every stages.
                s: [0.5, 1, 2, 0.75]
            );


            // You can comment or delete the following lines until
            // parameters.Random() to prevent randomization of parameters.

            Console.WriteLine("\r\n\r\n=========================================================================================");
            Console.WriteLine("                            GENERATING RANDOM PARAMETERS, PLEASE WAIT ...");
            Console.WriteLine("=========================================================================================\r\n\r\n");
            var sw = System.Diagnostics.Stopwatch.StartNew();
            parameters.Random();
            sw.Stop();
            Console.WriteLine($"  Randomization time: {sw.Elapsed}");
            Console.WriteLine("  Parameters:");
            Console.WriteLine($"      n: {parameters.n}");
            Console.WriteLine($"      d: {parameters.d}");
            Console.WriteLine($"      K: {parameters.K}");
            Console.WriteLine($"      M: [{parameters.M.Print()}]");
            Console.WriteLine($"      t: [{parameters.t.Print()}]");
            Console.WriteLine($"      s: [{parameters.s.Print()}]");

            Console.Write("\r\n >>> Press {ENTER} to compute the schedule.");
            Console.ReadLine();

            // Testing heuristic algorithm.
            var heuristic_result = FFSAlgorithm.Compute(parameters);

            // Testing fully enumerated semi-heuristic algorithm,
            // the "allResults" are ignored because we are only
            // interested in the best result.
            var enumeration_result = FFSAlgorithm.Enumerate(parameters, out _);

            Console.WriteLine("\r\n\r\n=========================================================================================");
            Console.WriteLine("                            HEURISTIC ALGORITHM RESULT");
            Console.WriteLine("=========================================================================================\r\n");

            // Display the heuristic result.
            Console.WriteLine(heuristic_result.ToString());

            Console.WriteLine("\r\n >>> Press {ENTER} to get the Enumeration result.");
            Console.ReadLine();

            Console.WriteLine("\r\n\r\n=========================================================================================");
            Console.WriteLine("                            ENUMERATION RESULT");
            Console.WriteLine("=========================================================================================\r\n");

            // Display the enumeration result.
            Console.WriteLine(enumeration_result.ToString());

            Console.WriteLine("\r\n >>> Press {ENTER} to get the algorithm comparison.");
            Console.ReadLine();

            Console.WriteLine("\r\n\r\n=========================================================================================");
            Console.WriteLine("                            COMPARISON RESULT");
            Console.WriteLine("=========================================================================================\r\n");

            // Display the comparison result.

            if (heuristic_result.TFa == enumeration_result.TFa)
            {
                Console.ForegroundColor = ConsoleColor.Green;

                Console.WriteLine(" The heuristic algorithm found the optimal solution!");
                Console.WriteLine($"   Both TFa (total actual flow time) is {heuristic_result.TFa}");

                Console.ForegroundColor = ConsoleColor.White;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;

                Console.WriteLine(" The heuristic might not producing optimal solution.");
                Console.WriteLine($"    Heuristic");
                Console.WriteLine($"      c   : {heuristic_result.IndexC + 1}");
                Console.WriteLine($"      N   : {heuristic_result.N}");
                Console.WriteLine($"      TFa : {heuristic_result.TFa.Round()}");

                Console.WriteLine($"\r\n    Enumeration");
                Console.WriteLine($"      c   : {enumeration_result.IndexC + 1}");
                Console.WriteLine($"      N   : {enumeration_result.N}");
                Console.WriteLine($"      TFa : {enumeration_result.TFa.Round()}");

                Console.WriteLine($"\r\n    Performance");
                if (heuristic_result.IndexC == enumeration_result.IndexC) Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"      c   : {(heuristic_result.IndexC == enumeration_result.IndexC ? "MATCH" : "MISS")}");
                if (heuristic_result.IndexC == enumeration_result.IndexC && heuristic_result.N == enumeration_result.N) Console.ForegroundColor = ConsoleColor.Green;
                else Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"      N   : {(heuristic_result.IndexC == enumeration_result.IndexC && heuristic_result.N == enumeration_result.N ? "MATCH" : "MISS")}");
                Console.WriteLine($"      TFa : +{(heuristic_result.TFa - enumeration_result.TFa).Round()} ({(1 - (heuristic_result.TFa - enumeration_result.TFa) / enumeration_result.TFa).Round() * 100}% similarity)");

                Console.ForegroundColor = ConsoleColor.White;
            }

            Console.Write("\r\n\r\nProgram completed.\r\nLeave blankg and press {ENTER} to exit.\r\nType \"R\" (just retry) or \"RC\" (retry and clear) then {ENTER} to try again: ");
            var response = Console.ReadLine().Trim().ToUpperInvariant();
            if (response.Length != 0 && response[0] == 'R')
            {
                if (response.Length == 1)
                    return Main();
                if (response == "RC")
                {
                    Console.Clear();
                    return Main();
                }
            }

            // End.
            return 0;
        }
    }
}