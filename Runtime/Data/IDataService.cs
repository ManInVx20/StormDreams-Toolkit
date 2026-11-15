using System.Collections.Generic;

namespace StormDreams.Toolkit.Data
{
    public interface IDataService
    {
        void Save<T>(T data, string fileName, bool overwrite = true);
        T Load<T>(string fileName);
        void Delete(string fileName);
        void DeleteAll();
        IEnumerable<string> ListSavedFiles();
    }
}
