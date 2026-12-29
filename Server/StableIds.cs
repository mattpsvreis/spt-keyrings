using System.Security.Cryptography;
using System.Text;
using SPTarkov.Server.Core.Models.Common;

namespace Dark.Keyrings.Server;

internal static class StableIds
{
    public static MongoId For(string seed)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes("dark.keyrings." + seed));
        return new MongoId(Convert.ToHexString(hash)[..24].ToLowerInvariant());
    }
}
