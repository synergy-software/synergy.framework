using System.IO;
using System.Text;

namespace Synergy.Catalogue
{
    /// <summary>
    /// Writes generated text files - reports, snapshots, generated code - so that regenerating one
    /// changes nothing but its content. It keeps the line endings the file already has (LF for a new
    /// file) and its byte order mark, whatever the operating system the generator runs on, and leaves
    /// the file untouched when the content would not change.
    /// </summary>
#if INTERNALS
    internal
#else
    public
#endif
        static class TextFile
    {
        private const string WindowsNewLine = "\r\n";
        private const string UnixNewLine = "\n";

        private static readonly byte[] Utf8ByteOrderMark = { 0xEF, 0xBB, 0xBF };

        /// <summary>
        /// Writes <paramref name="content"/> to <paramref name="path"/> and returns it as the file
        /// holds it - with the file's line endings.
        /// </summary>
        public static string Write(string path, string content)
        {
            if (File.Exists(path) == false)
            {
                var unix = content.ReplaceLineEndings(UnixNewLine);
                File.WriteAllText(path, unix);
                return unix;
            }

            var existing = File.ReadAllText(path);
            var newLine = existing.Contains(WindowsNewLine) ? WindowsNewLine : UnixNewLine;
            var normalized = content.ReplaceLineEndings(newLine);

            if (normalized != existing)
            {
                File.WriteAllText(path, normalized, new UTF8Encoding(encoderShouldEmitUTF8Identifier: HasByteOrderMark(path)));
            }

            return normalized;
        }

        private static bool HasByteOrderMark(string path)
        {
            var start = new byte[Utf8ByteOrderMark.Length];

            using (var file = File.OpenRead(path))
            {
                var read = file.Read(start, 0, start.Length);

                return read == start.Length
                    && start[0] == Utf8ByteOrderMark[0]
                    && start[1] == Utf8ByteOrderMark[1]
                    && start[2] == Utf8ByteOrderMark[2];
            }
        }
    }
}
