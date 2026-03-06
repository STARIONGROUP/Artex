using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace PackageRegistry.Storage;

public interface IPackageStorage
{
    Task StoreAsync(string path, Stream content);
    Task<Stream?> ReadAsync(string path);
    Task<bool> ExistsAsync(string path);
    Task DeleteAsync(string path);
    IEnumerable<string> List(string prefix);
    long GetSize(string path);
}
