using System.IO;

namespace Rhyous.EasyCsv
{
    public interface ICsvSerializer
    {
        T Deserialize<T>(Stream csvStream) where T : new();
        T Deserialize<T>(string csvString) where T : new();
        string Serialize(object o, string delimn = ",");
    }
}