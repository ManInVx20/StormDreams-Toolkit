using System.IO;

namespace StormDreams.Toolkit.Data
{
    public class BinaryFileDataService : FileDataService<byte[]>
    {
        private const string FILE_EXTENSION = "bin";

        public BinaryFileDataService()
            : base(new BinarySerializer(), FILE_EXTENSION)
        {
        }

        protected override void WriteFile(string filePath, byte[] content) => File.WriteAllBytes(filePath, content);

        protected override byte[] ReadFile(string filePath) => File.ReadAllBytes(filePath);
    }
}
