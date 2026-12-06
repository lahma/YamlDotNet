// This file is part of YamlDotNet - A .NET library for YAML.
// Copyright (c) Antoine Aubry and contributors
//
// Permission is hereby granted, free of charge, to any person obtaining a copy of
// this software and associated documentation files (the "Software"), to deal in
// the Software without restriction, including without limitation the rights to
// use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies
// of the Software, and to permit persons to whom the Software is furnished to do
// so, subject to the following conditions:
//
// The above copyright notice and this permission notice shall be included in all
// copies or substantial portions of the Software.
//
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
// AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
// SOFTWARE.

namespace YamlDotNet.Core
{
    /// <summary>
    /// The potential simple key of one flow level. The scanner keeps one instance per level and
    /// refills it with <see cref="MarkAsPossible"/>, so saving a key does not allocate.
    /// </summary>
    internal sealed class SimpleKey
    {
        public bool IsPossible { get; private set; }

        public void MarkAsImpossible()
        {
            IsPossible = false;
        }

        public bool IsRequired { get; private set; }
        public int TokenNumber { get; private set; }

        // The position is copied out of the scanner's cursor rather than kept in a Cursor of its
        // own. Until the first MarkAsPossible it is the start of the input, as in a new Cursor:
        // Index and LineOffset are zero-based and Line is one-based.
        public long Index { get; private set; }
        public long Line { get; private set; } = 1;
        public long LineOffset { get; private set; }

        public Mark Mark => new Mark(Index, Line, LineOffset + 1);

        public void MarkAsPossible(bool isRequired, int tokenNumber, Cursor cursor)
        {
            IsPossible = true;
            IsRequired = isRequired;
            TokenNumber = tokenNumber;
            Index = cursor.Index;
            Line = cursor.Line;
            LineOffset = cursor.LineOffset;
        }
    }
}
