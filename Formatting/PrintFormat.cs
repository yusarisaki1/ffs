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
    using System.ComponentModel;
    using System.Diagnostics;
    using System.Globalization;

    [Serializable]
    public sealed partial class PrintFormat
    {
        public static readonly PrintFormat Default = new();

        [DebuggerBrowsable(DebuggerBrowsableState.Never), EditorBrowsable(EditorBrowsableState.Never)]
        internal string VectorOpen_;
        [DebuggerBrowsable(DebuggerBrowsableState.Never), EditorBrowsable(EditorBrowsableState.Never)]
        internal string VectorClose_;
        [DebuggerBrowsable(DebuggerBrowsableState.Never), EditorBrowsable(EditorBrowsableState.Never)]
        internal string VectorSplits_;

        [DebuggerBrowsable(DebuggerBrowsableState.Never), EditorBrowsable(EditorBrowsableState.Never)]
        internal string MatrixOpen_;
        [DebuggerBrowsable(DebuggerBrowsableState.Never), EditorBrowsable(EditorBrowsableState.Never)]
        internal string MatrixClose_;
        [DebuggerBrowsable(DebuggerBrowsableState.Never), EditorBrowsable(EditorBrowsableState.Never)]
        internal string MatrixSplits_;

        [DebuggerBrowsable(DebuggerBrowsableState.Never), EditorBrowsable(EditorBrowsableState.Never)]
        internal int DefaultDigits_;
        [DebuggerBrowsable(DebuggerBrowsableState.Never), EditorBrowsable(EditorBrowsableState.Never)]
        internal string FloatFormat_;
        [DebuggerBrowsable(DebuggerBrowsableState.Never), EditorBrowsable(EditorBrowsableState.Never)]
        internal string Int32Format_;
        [DebuggerBrowsable(DebuggerBrowsableState.Never), EditorBrowsable(EditorBrowsableState.Never)]
        internal string DateFormat_;

        [DebuggerBrowsable(DebuggerBrowsableState.Never), EditorBrowsable(EditorBrowsableState.Never)]
        internal CultureInfo CultureInfo_;
        [DebuggerBrowsable(DebuggerBrowsableState.Never), EditorBrowsable(EditorBrowsableState.Never)]
        internal PrintStates FormatFlags_;

        public PrintFormat() => _ = this.LoadSetting();

        public PrintFormat(bool loadSettings)
        {
            if (loadSettings) _ = this.LoadSetting();
        }

        public PrintFormat LoadSetting()
        {
            var flags = PrintStates.None;
            var config = Properties.Settings.Default;
            if (config.PrintVectorOpen is string value && value.Length != 0)
            {
                if (value.Length == 1) flags |= PrintStates.MatrixOpen | PrintStates.MatrixOpen1;
                else flags |= PrintStates.MatrixOpen;
                this.VectorOpen_ = value;
            }
            else this.VectorOpen_ = null;
            if ((value = config.PrintVectorClose) is not null && value.Length != 0)
            {
                if (value.Length == 1) flags |= PrintStates.VectorClose | PrintStates.VectorClose1;
                else flags |= PrintStates.VectorClose;
                this.VectorClose_ = value;
            }
            else this.VectorClose_ = null;
            if ((value = config.PrintVectorSplits) is not null && value.Length != 0)
            {
                if (value.Length == 1) flags |= PrintStates.VectorSplits | PrintStates.VectorSplits1;
                else flags |= PrintStates.VectorSplits;
                this.VectorSplits_ = value;
            }
            else this.VectorSplits_ = null;
            if ((value = config.PrintVectorAligns) is not null && value.Length == 1)
                flags |= (value == "R" ? PrintStates.VectorAlignR : PrintStates.MatrixAlignL);

            if ((value = config.PrintMatrixOpen) is not null && value.Length != 0)
            {
                if (value.Length == 1) flags |= PrintStates.MatrixOpen | PrintStates.MatrixOpen1;
                else flags |= PrintStates.MatrixOpen;
                this.MatrixOpen_ = value;
            }
            else this.MatrixOpen_ = null;
            if ((value = config.PrintMatrixClose) is not null && value.Length != 0)
            {
                if (value.Length == 1) flags |= PrintStates.MatrixClose | PrintStates.MatrixClose1;
                else flags |= PrintStates.MatrixClose;
                this.MatrixClose_ = value;
            }
            else this.MatrixClose_ = null;
            if ((value = config.PrintMatrixSplits) is not null && value.Length != 0)
            {
                if (value.Length == 1) flags |= PrintStates.MatrixSplits | PrintStates.MatrixSplits1;
                else flags |= PrintStates.MatrixSplits;
                this.MatrixSplits_ = value;
            }
            else this.MatrixSplits_ = null;
            if ((value = config.PrintMatrixAligns) is not null && value.Length == 1)
                flags |= (value == "R" ? PrintStates.MatrixAlignR : PrintStates.MatrixAlignL);

            var number = config.PrintRoundDigits;
            if (number >= 0 && number <= 15)
            {
                this.DefaultDigits_ = number;
                flags |= PrintStates.DefaultDigits;
            }
            else
            {
                this.DefaultDigits_ = -1;
            }
            if ((value = config.PrintFloatFormat) is not null && value.Length != 0 && (value = value.Trim()).Length != 0)
            {
                this.FloatFormat_ = value;
                flags |= PrintStates.FloatFormat;
            }
            else this.FloatFormat_ = null;

            if ((value = config.PrintInt32Format) is not null && value.Length != 0 && (value = value.Trim()).Length != 0)
            {
                this.Int32Format_ = value;
                flags |= PrintStates.Int32Format;
            }
            else this.Int32Format_ = null;

            if ((value = config.PrintDateFormat) is not null && value.Length != 0 && (value = value.Trim()).Length != 0)
            {
                this.DateFormat_ = value;
                flags |= PrintStates.DateFormat;
            }
            else this.DateFormat_ = null;

            if ((number = config.PrintCultureInfo) != 0)
            {
                try
                {
                    this.CultureInfo_ = CultureInfo.GetCultureInfo(number);
                }
                catch
                {
                    this.CultureInfo_ = CultureInfo.InvariantCulture;
                    config.PrintCultureInfo = 0;
                    config.Save();
                }
            }
            else
            {
                this.CultureInfo_ = CultureInfo.InvariantCulture;
            }
            this.FormatFlags_ = flags;
            return this;
        }

        public void SaveSetting()
        {
            var flags = this.FormatFlags_;
            var config = Properties.Settings.Default;
            config.PrintVectorOpen = (flags & PrintStates.VectorOpen) != 0 ? this.VectorOpen_ : null;
            config.PrintVectorClose = (flags & PrintStates.VectorClose) != 0 ? this.VectorClose_ : null;
            config.PrintVectorSplits = (flags & PrintStates.VectorSplits) != 0 ? this.VectorSplits_ : null;
            config.PrintVectorAligns = (flags & PrintStates.VectorAligns) != 0 ? (flags & PrintStates.VectorAlignL) != 0 ? "L" : "R" : null;
            config.PrintMatrixOpen = (flags & PrintStates.MatrixOpen) != 0 ? this.MatrixOpen_ : null;
            config.PrintMatrixClose = (flags & PrintStates.MatrixClose) != 0 ? this.MatrixClose_ : null;
            config.PrintMatrixSplits = (flags & PrintStates.MatrixSplits) != 0 ? this.MatrixSplits_ : null;
            config.PrintMatrixAligns = (flags & PrintStates.MatrixAligns) != 0 ? (flags & PrintStates.MatrixAlignL) != 0 ? "L" : "R" : null;
            config.PrintRoundDigits = (flags & PrintStates.DefaultDigits) != 0 ? this.DefaultDigits_ : -1;
            config.PrintFloatFormat = (flags & PrintStates.FloatFormat) != 0 ? this.FloatFormat_ : null;
            config.PrintInt32Format = (flags & PrintStates.Int32Format) != 0 ? this.Int32Format_ : null;
            config.PrintDateFormat = (flags & PrintStates.DateFormat) != 0 ? this.DateFormat_ : null;
            config.PrintCultureInfo = this.CultureInfo.LCID;
            config.Save();
        }

        public string VectorOpen
        {
            get => this.VectorOpen_;
            set
            {
                if (value != this.VectorOpen_)
                {
                    var flags = this.FormatFlags_;
                    if (value is null || value.Length == 0)
                    {
                        this.VectorOpen_ = null;
                        flags &= ~(PrintStates.VectorOpen | PrintStates.VectorOpen1);
                    }
                    else
                    {
                        this.VectorOpen_ = value;
                        if (value.Length == 1) flags |= (PrintStates.VectorOpen | PrintStates.VectorOpen1);
                        else flags &= (~PrintStates.VectorOpen1) | PrintStates.VectorOpen;
                    }
                    this.FormatFlags_ = flags;
                }
            }
        }

        public string VectorClose
        {
            get => this.VectorClose_;
            set
            {
                if (value != this.VectorClose_)
                {
                    var flags = this.FormatFlags_;
                    if (value is null || value.Length == 0)
                    {
                        this.VectorClose_ = null;
                        flags &= ~(PrintStates.VectorClose | PrintStates.VectorClose1);
                    }
                    else
                    {
                        this.VectorClose_ = value;
                        if (value.Length == 1) flags |= (PrintStates.VectorClose | PrintStates.VectorClose1);
                        else flags &= (~PrintStates.VectorClose1) | PrintStates.VectorClose;
                    }
                    this.FormatFlags_ = flags;
                }
            }
        }

        public string VectorSplits
        {
            get => this.VectorSplits_;
            set
            {
                if (value != this.VectorSplits_)
                {
                    var flags = this.FormatFlags_;
                    if (value is null || value.Length == 0)
                    {
                        this.VectorSplits_ = null;
                        flags &= ~(PrintStates.VectorSplits | PrintStates.VectorSplits1);
                    }
                    else
                    {
                        this.VectorSplits_ = value;
                        if (value.Length == 1) flags |= (PrintStates.VectorSplits | PrintStates.VectorSplits1);
                        else flags &= (~PrintStates.VectorSplits1) | PrintStates.VectorSplits;
                    }
                    this.FormatFlags_ = flags;
                }
            }
        }

        public AlignMode VectorAligns
        {
            get
            {
                var flags = this.FormatFlags_;
                return (flags & PrintStates.VectorAligns) switch
                {
                    PrintStates.VectorAlignR => AlignMode.Right,
                    PrintStates.VectorAlignL => AlignMode.Left,
                    _ => AlignMode.None,
                };
            }
            set
            {
                var flags = this.FormatFlags_;
                flags &= ~PrintStates.VectorAligns;
                if (value != AlignMode.None)
                {
                    if (value == AlignMode.Left) flags |= PrintStates.VectorAlignL;
                    else flags |= PrintStates.VectorAlignR;
                }
                this.FormatFlags_ = flags;
            }
        }

        public string MatrixOpen
        {
            get => this.MatrixOpen_;
            set
            {
                if (value != this.MatrixOpen_)
                {
                    var flags = this.FormatFlags_;
                    if (value is null || value.Length == 0)
                    {
                        this.MatrixOpen_ = null;
                        flags &= ~(PrintStates.MatrixOpen | PrintStates.MatrixOpen1);
                    }
                    else
                    {
                        this.MatrixOpen_ = value;
                        if (value.Length == 1) flags |= (PrintStates.MatrixOpen | PrintStates.MatrixOpen1);
                        else flags &= (~PrintStates.MatrixOpen1) | PrintStates.MatrixOpen;
                    }
                    this.FormatFlags_ = flags;
                }
            }
        }

        public string MatrixClose
        {
            get => this.MatrixClose_;
            set
            {
                if (value != this.MatrixClose_)
                {
                    var flags = this.FormatFlags_;
                    if (value is null || value.Length == 0)
                    {
                        this.MatrixClose_ = null;
                        flags &= ~(PrintStates.MatrixClose | PrintStates.MatrixClose1);
                    }
                    else
                    {
                        this.MatrixClose_ = value;
                        if (value.Length == 1) flags |= (PrintStates.MatrixClose | PrintStates.MatrixClose1);
                        else flags &= (~PrintStates.MatrixClose1) | PrintStates.MatrixClose;
                    }
                    this.FormatFlags_ = flags;
                }
            }
        }

        public string MatrixSplits
        {
            get => this.MatrixSplits_;
            set
            {
                if (value != this.MatrixSplits_)
                {
                    var flags = this.FormatFlags_;
                    if (value is null || value.Length == 0)
                    {
                        this.MatrixSplits_ = null;
                        flags &= ~(PrintStates.MatrixSplits | PrintStates.MatrixSplits1);
                    }
                    else
                    {
                        this.MatrixSplits_ = value;
                        if (value.Length == 1) flags |= (PrintStates.MatrixSplits | PrintStates.MatrixSplits1);
                        else flags &= (~PrintStates.MatrixSplits1) | PrintStates.MatrixSplits;
                    }
                    this.FormatFlags_ = flags;
                }
            }
        }

        public AlignMode MatrixAligns
        {
            get
            {
                var flags = this.FormatFlags_;
                return (flags & PrintStates.MatrixAligns) switch
                {
                    PrintStates.MatrixAlignR => AlignMode.Right,
                    PrintStates.MatrixAlignL => AlignMode.Left,
                    _ => AlignMode.None,
                };
            }
            set
            {
                var flags = this.FormatFlags_;
                flags &= ~PrintStates.MatrixAligns;
                if (value != AlignMode.None)
                {
                    if (value == AlignMode.Left) flags |= PrintStates.MatrixAlignL;
                    else flags |= PrintStates.MatrixAlignR;
                }
                this.FormatFlags_ = flags;
            }
        }

        public int DefaultDigits
        {
            get => this.DefaultDigits_;
            set
            {
                if (value != this.DefaultDigits_)
                {
                    var flags = this.FormatFlags_;
                    if (value < 0 || value > 15)
                    {
                        this.DefaultDigits_ = -1;
                        this.FormatFlags_ = flags & ~PrintStates.DefaultDigits;
                    }
                    else
                    {
                        this.DefaultDigits_ = value;
                        this.FormatFlags_ = flags | PrintStates.DefaultDigits;
                    }
                }
            }
        }

        public string FloatFormat
        {
            get => this.FloatFormat_;
            set
            {
                if (value != this.FloatFormat_)
                {
                    var flags = this.FormatFlags_;
                    if (value is null || value.Length == 0 || (value = value.Trim()).Length == 0)
                    {
                        this.FloatFormat_ = null;
                        flags &= ~PrintStates.FloatFormat;
                    }
                    else
                    {
                        this.FloatFormat_ = value;
                        flags |= PrintStates.FloatFormat;
                    }
                    this.FormatFlags_ = flags;
                }
            }
        }

        public string Int32Format
        {
            get => this.Int32Format_;
            set
            {
                if (value != this.Int32Format_)
                {
                    var flags = this.FormatFlags_;
                    if (value is null || value.Length == 0 || (value = value.Trim()).Length == 0)
                    {
                        this.Int32Format_ = null;
                        flags &= ~PrintStates.Int32Format;
                    }
                    else
                    {
                        this.Int32Format_ = value;
                        flags |= PrintStates.Int32Format;
                    }
                    this.FormatFlags_ = flags;
                }
            }
        }

        public string DateFormat
        {
            get => this.DateFormat_;
            set
            {
                if (value != this.DateFormat_)
                {
                    var flags = this.FormatFlags_;
                    if (value is null || value.Length == 0 || (value = value.Trim()).Length == 0)
                    {
                        this.DateFormat_ = null;
                        flags &= ~PrintStates.DateFormat;
                    }
                    else
                    {
                        this.DateFormat_ = value;
                        flags |= PrintStates.DateFormat;
                    }
                    this.FormatFlags_ = flags;
                }
            }
        }

        public CultureInfo CultureInfo
        {
            get
            {
                if (this.CultureInfo_ is CultureInfo value) return value;
                this.CultureInfo_ = value = System.Globalization.CultureInfo.InvariantCulture;
                return value;
            }
            set
            {
                if (value != this.CultureInfo_)
                {
                    this.CultureInfo_ = value;
                }
            }
        }

        public PrintStates FormatFlags => this.FormatFlags_;

        public override string ToString() => this.FormatFlags_.ToString();
    }
}