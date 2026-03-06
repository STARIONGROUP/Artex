using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace PackageRegistry.Storage;

public class FileSystemPackageStorage : IPackageStorage
{
    private readonly string _root;

    public FileSystemPackageStorage(IConfiguration config)
    {
        _root = config["Storage:Path"] ?? Path.Combine(Directory.GetCurrentDirectory(), "packages");
        Directory.CreateDirectory(_root);
    }

    private string Full(string path) => Path.Combine(_root, path.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));

    public async Task StoreAsync(string path, Stream content)
    {
        var full = Full(path);
        Directory.CreateDirectory(Path.GetDirectoryName(full)!);
        using var fs = File.Create(full);
        await content.CopyToAsync(fs);
    }

    public Task<Stream?> ReadAsync(string path)
    {
        var full = Full(path);
        if (!File.Exists(full)) return Task.FromResult<Stream?>(null);
        return Task.FromResult<Stream?>(File.OpenRead(full));
    }

    public Task<bool> ExistsAsync(string path) => Task.FromResult(File.Exists(Full(path)));

    public Task DeleteAsync(string path)
    {
        var full = Full(path);
        if (File.Exists(full)) File.Delete(full);
        return Task.CompletedTask;
    }

    public IEnumerable<string> List(string prefix)
    {
        var full = Full(prefix);
        if (!Directory.Exists(full)) return [];
        return Directory.EnumerateFiles(full, "*", SearchOption.AllDirectories)
            .Select(f => f.Replace(_root, "").Replace(Path.DirectorySeparatorChar, '/').TrimStart('/'));
    }

    public long GetSize(string path)
    {
        var full = Full(path);
        return File.Exists(full) ? new FileInfo(full).Length : 0;
    }
}
