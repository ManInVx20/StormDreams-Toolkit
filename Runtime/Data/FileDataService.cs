using System.Collections.Generic;
using System.IO;
using StormDreams.Toolkit.Utilities;
using UnityEngine;

namespace StormDreams.Toolkit.Data
{
    /// <summary>
    /// Shared file-based <see cref="IDataService"/> logic. Subclasses only decide how content of
    /// <typeparamref name="TFormat"/> is written to and read from disk.
    /// </summary>
    /// <typeparam name="TFormat">The serialized representation, such as string or byte[].</typeparam>
    public abstract class FileDataService<TFormat> : IDataService
    {
        private const string STORAGE_FOLDER_NAME = "Data";

        private readonly ISerializer<TFormat> _serializer;
        private readonly string _fileExtension;
        private readonly string _storagePath;

        protected FileDataService(ISerializer<TFormat> serializer, string fileExtension)
        {
            _serializer = serializer;
            _fileExtension = fileExtension;
            _storagePath = Path.Combine(Application.persistentDataPath, STORAGE_FOLDER_NAME);
            if (!Directory.Exists(_storagePath))
            {
                Directory.CreateDirectory(_storagePath);
            }
        }

        public void Save<T>(T data, string fileName, bool overwrite = true)
        {
            string filePath = GetFilePath(fileName);
            if (!overwrite && File.Exists(filePath))
            {
                throw new IOException($"File '{fileName}' already exists and overwrite is set to false.");
            }

            // Failures propagate to the caller; DataManager logs them once with the full stack trace.
            TFormat serializedData = _serializer.Serialize(data);
            WriteFile(filePath, serializedData);
            SDLogger.Success($"Saved data to: {filePath}");
        }

        public T Load<T>(string fileName)
        {
            string filePath = GetFilePath(fileName);
            if (!File.Exists(filePath))
            {
                SDLogger.Warning($"Save file not found at: {filePath}");
                return default;
            }

            TFormat serializedData = ReadFile(filePath);
            T data = _serializer.Deserialize<T>(serializedData);
            SDLogger.Success($"Loaded data from: {filePath}");

            return data;
        }

        public void Delete(string fileName)
        {
            string filePath = GetFilePath(fileName);
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                SDLogger.Info($"Deleted save file: {filePath}");
            }
        }

        public void DeleteAll()
        {
            foreach (string filePath in Directory.GetFiles(_storagePath, $"*.{_fileExtension}"))
            {
                File.Delete(filePath);
            }

            SDLogger.Warning("Deleted all save files.");
        }

        public IEnumerable<string> ListSavedFiles()
        {
            foreach (string filePath in Directory.GetFiles(_storagePath, $"*.{_fileExtension}"))
            {
                yield return Path.GetFileNameWithoutExtension(filePath);
            }
        }

        protected abstract void WriteFile(string filePath, TFormat content);

        protected abstract TFormat ReadFile(string filePath);

        private string GetFilePath(string fileName) => Path.Combine(_storagePath, $"{fileName}.{_fileExtension}");
    }
}
