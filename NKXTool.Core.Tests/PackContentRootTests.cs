namespace NKXTool.Core.Tests;

using System.Text;
using NKXTool.Core;
using NKXTool.Core.Common;
using NKXTool.Core.Containers.Nicnt;
using NKXTool.Core.Containers.Nkx;
using Xunit;

public class PackContentRootTests
{
    private static string CreateRoot() =>
        Path.Combine(Path.GetTempPath(), "nkxtool_root_" + Guid.NewGuid().ToString("N"));

    [Fact]
    public async Task PackingNkrFromArbitraryFolderUsesResourcesRoot()
    {
        string root = CreateRoot();
        string source = Path.Combine(root, "payload");
        Directory.CreateDirectory(source);

        try
        {
            File.WriteAllText(Path.Combine(source, "script.txt"), "script");

            await NkxArchiveWriter.PackAsync(new NkxArchiveWriter.PackOptions
            {
                SourcePathOrFileList = source,
                OutputFilePath = Path.Combine(root, "out.nkr")
            });

            using var archive = NkxArchive.Open(Path.Combine(root, "out.nkr"));
            ArchiveEntry entry = Assert.Single(archive.Entries, e => !e.IsDirectory);
            Assert.Equal(@"Resources\script.txt", entry.RelativePath);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public async Task PackingNkrFromExtractionRootSelectsResourcesOnly()
    {
        string root = CreateRoot();
        string extractionRoot = Path.Combine(root, "Extract");
        Directory.CreateDirectory(Path.Combine(extractionRoot, "Samples"));
        Directory.CreateDirectory(Path.Combine(extractionRoot, "Resources"));

        try
        {
            File.WriteAllText(Path.Combine(extractionRoot, "Samples", "kick.wav"), "audio");
            File.WriteAllText(Path.Combine(extractionRoot, "Resources", "script.txt"), "script");

            await NkxArchiveWriter.PackAsync(new NkxArchiveWriter.PackOptions
            {
                SourcePathOrFileList = extractionRoot,
                OutputFilePath = Path.Combine(root, "out.nkr")
            });

            using var archive = NkxArchive.Open(Path.Combine(root, "out.nkr"));
            ArchiveEntry entry = Assert.Single(archive.Entries, e => !e.IsDirectory);
            Assert.Equal(@"Resources\script.txt", entry.RelativePath);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public async Task PackingNkxFromExtractionRootSelectsSamplesOnly()
    {
        string root = CreateRoot();
        string extractionRoot = Path.Combine(root, "Extract");
        Directory.CreateDirectory(Path.Combine(extractionRoot, "Samples"));
        Directory.CreateDirectory(Path.Combine(extractionRoot, "Resources"));

        try
        {
            File.WriteAllText(Path.Combine(extractionRoot, "Samples", "kick.wav"), "audio");
            File.WriteAllText(Path.Combine(extractionRoot, "Resources", "script.txt"), "script");

            await NkxArchiveWriter.PackAsync(new NkxArchiveWriter.PackOptions
            {
                SourcePathOrFileList = extractionRoot,
                OutputFilePath = Path.Combine(root, "out.nkx")
            });

            using var archive = NkxArchive.Open(Path.Combine(root, "out.nkx"));
            ArchiveEntry entry = Assert.Single(archive.Entries, e => !e.IsDirectory);
            Assert.Equal(@"Samples\kick.wav", entry.RelativePath);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public async Task PackingTheResourcesSubfolderDoesNotDoubleTheRoot()
    {
        string root = CreateRoot();
        string extractionRoot = Path.Combine(root, "Extract");
        string resources = Path.Combine(extractionRoot, "Resources");
        Directory.CreateDirectory(resources);

        try
        {
            File.WriteAllText(Path.Combine(resources, "script.txt"), "script");

            await NkxArchiveWriter.PackAsync(new NkxArchiveWriter.PackOptions
            {
                SourcePathOrFileList = resources,
                OutputFilePath = Path.Combine(root, "out.nkr")
            });

            using var archive = NkxArchive.Open(Path.Combine(root, "out.nkr"));
            ArchiveEntry entry = Assert.Single(archive.Entries, e => !e.IsDirectory);
            Assert.Equal(@"Resources\script.txt", entry.RelativePath);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public async Task PackingNkrFromFileListUsesResourcesRoot()
    {
        string root = CreateRoot();
        string extractionRoot = Path.Combine(root, "Extract");
        Directory.CreateDirectory(Path.Combine(extractionRoot, "Resources"));
        string listFile = Path.Combine(extractionRoot, "files.txt");

        try
        {
            File.WriteAllText(Path.Combine(extractionRoot, "Resources", "script.txt"), "script");
            File.WriteAllText(listFile, @"Resources\script.txt");

            await NkxArchiveWriter.PackAsync(new NkxArchiveWriter.PackOptions
            {
                SourcePathOrFileList = "@" + listFile,
                OutputFilePath = Path.Combine(root, "out.nkr")
            });

            using var archive = NkxArchive.Open(Path.Combine(root, "out.nkr"));
            ArchiveEntry entry = Assert.Single(archive.Entries, e => !e.IsDirectory);
            Assert.Equal(@"Resources\script.txt", entry.RelativePath);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public async Task PackingNkrFromSamplesFolderFailsWithClearMessage()
    {
        string root = CreateRoot();
        string samples = Path.Combine(root, "Extract", "Samples");
        Directory.CreateDirectory(samples);

        try
        {
            File.WriteAllText(Path.Combine(samples, "kick.wav"), "audio");

            InvalidOperationException error = await Assert.ThrowsAsync<InvalidOperationException>(
                () => NkxArchiveWriter.PackAsync(new NkxArchiveWriter.PackOptions
                {
                    SourcePathOrFileList = samples,
                    OutputFilePath = Path.Combine(root, "out.nkr")
                }));

            Assert.Contains("Resources", error.Message);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public async Task PackingNkrFromFileListWithSamplesEntriesFails()
    {
        string root = CreateRoot();
        string extractionRoot = Path.Combine(root, "Extract");
        Directory.CreateDirectory(Path.Combine(extractionRoot, "Samples"));
        string listFile = Path.Combine(extractionRoot, "files.txt");

        try
        {
            File.WriteAllText(Path.Combine(extractionRoot, "Samples", "kick.wav"), "audio");
            File.WriteAllText(listFile, @"Samples\kick.wav");

            InvalidOperationException error = await Assert.ThrowsAsync<InvalidOperationException>(
                () => NkxArchiveWriter.PackAsync(new NkxArchiveWriter.PackOptions
                {
                    SourcePathOrFileList = "@" + listFile,
                    OutputFilePath = Path.Combine(root, "out.nkr")
                }));

            Assert.Contains("Resources", error.Message);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public async Task NicntWriterProducesTheExpectedMonolithStructure()
    {
        string root = CreateRoot();
        string extractionRoot = Path.Combine(root, "Extract");
        string resources = Path.Combine(extractionRoot, "Resources");
        Directory.CreateDirectory(resources);

        try
        {
            File.WriteAllText(Path.Combine(resources, "artwork.png"), "image");
            File.WriteAllText(
                Path.Combine(extractionRoot, "ProductHints.xml"),
                "<ProductHints><Product><Name>Test Library</Name></Product></ProductHints>");
            File.WriteAllText(Path.Combine(extractionRoot, "ContentVersion.txt"), "1.2.3");

            string output = Path.Combine(root, "out.nicnt");
            await NicntArchiveWriter.PackAsync(
                output,
                "<ProductHints><Product><Name>Test Library</Name></Product></ProductHints>",
                "1.2.3",
                resources);

            byte[] header = new byte[16];
            using (var stream = File.OpenRead(output))
                stream.ReadExactly(header);
            Assert.Equal("/\\ NI FC MTD  /\\", Encoding.ASCII.GetString(header));

            using var archive = NkxArchive.Open(output);
            Assert.Equal(ArchiveType.Nicnt, archive.ArchiveType);
            Assert.Contains(archive.Entries, e => e.RelativePath == "ContentVersion.txt");
            Assert.Contains(archive.Entries, e => e.RelativePath == "Test Library.xml");
            Assert.Contains(archive.Entries, e => e.RelativePath == @"Resources\artwork.png");
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }
}
