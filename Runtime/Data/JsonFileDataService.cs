using System.IO;

namespace StormDreams.Toolkit.Data
{
    public class JsonFileDataService : FileDataService<string>
    {
        private const string FILE_EXTENSION = "json";

        public JsonFileDataService()
            : base(new JsonSerializer(), FILE_EXTENSION)
        {
        }

        protected override void WriteFile(string filePath, string content) => File.WriteAllText(filePath, content);

        protected override string ReadFile(string filePath) => File.ReadAllText(filePath);
    }
}
