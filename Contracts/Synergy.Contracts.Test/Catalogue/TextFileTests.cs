using System;
using System.IO;
using System.Text;
using Synergy.Catalogue;
using Xunit;

namespace Synergy.Contracts.Test.Catalogue;

public class TextFileTests : IDisposable
{
    private readonly string _path = Path.Combine(Path.GetTempPath(), $"TextFile-{Guid.NewGuid():N}.txt");

    [Fact]
    public void a_new_file_gets_unix_line_endings()
    {
        TextFile.Write(_path, "first\r\nsecond\r\n");

        Assert.Equal("first\nsecond\n", File.ReadAllText(_path));
    }

    [Fact]
    public void a_file_with_unix_line_endings_keeps_them()
    {
        File.WriteAllText(_path, "old\n");

        TextFile.Write(_path, "first\r\nsecond\r\n");

        Assert.Equal("first\nsecond\n", File.ReadAllText(_path));
    }

    [Fact]
    public void a_file_with_windows_line_endings_keeps_them()
    {
        File.WriteAllText(_path, "old\r\n");

        TextFile.Write(_path, "first\nsecond\n");

        Assert.Equal("first\r\nsecond\r\n", File.ReadAllText(_path));
    }

    [Fact]
    public void a_file_whose_content_differs_only_in_line_endings_is_not_written()
    {
        File.WriteAllText(_path, "first\nsecond\n");
        var lastWrite = new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        File.SetLastWriteTimeUtc(_path, lastWrite);

        TextFile.Write(_path, "first\r\nsecond\r\n");

        Assert.Equal(lastWrite, File.GetLastWriteTimeUtc(_path));
    }

    [Fact]
    public void writing_a_new_file_returns_the_content_with_unix_line_endings()
    {
        var written = TextFile.Write(_path, "first\r\nsecond\r\n");

        Assert.Equal("first\nsecond\n", written);
    }

    [Fact]
    public void writing_a_file_returns_the_content_with_its_line_endings()
    {
        File.WriteAllText(_path, "old\r\n");

        var written = TextFile.Write(_path, "first\nsecond\n");

        Assert.Equal("first\r\nsecond\r\n", written);
    }

    [Fact]
    public void writing_an_unchanged_file_returns_its_content()
    {
        File.WriteAllText(_path, "first\r\nsecond\r\n");

        var written = TextFile.Write(_path, "first\nsecond\n");

        Assert.Equal("first\r\nsecond\r\n", written);
    }

    [Fact]
    public void a_file_with_a_byte_order_mark_keeps_it()
    {
        File.WriteAllText(_path, "old\n", new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));

        TextFile.Write(_path, "new\n");

        Assert.Equal(new byte[] { 0xEF, 0xBB, 0xBF, (byte)'n', (byte)'e', (byte)'w', (byte)'\n' }, File.ReadAllBytes(_path));
    }

    [Fact]
    public void a_file_without_a_byte_order_mark_gets_none()
    {
        File.WriteAllText(_path, "old\n", new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));

        TextFile.Write(_path, "new\n");

        Assert.Equal(new byte[] { (byte)'n', (byte)'e', (byte)'w', (byte)'\n' }, File.ReadAllBytes(_path));
    }

    public void Dispose()
    {
        if (File.Exists(_path))
            File.Delete(_path);
    }
}
