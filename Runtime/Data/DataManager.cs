using System.Collections.Generic;
using StormDreams.Toolkit.Core;
using StormDreams.Toolkit.Utilities;
using UnityEngine;
using ZLinq;

namespace StormDreams.Toolkit.Data
{
    /// <summary>
    /// A persistent singleton manager responsible for coordinating save and load operations,
    /// abstracting underlying file serialization, and facilitating automated scene data binding.
    /// </summary>
    public class DataManager : PersistentMonoSingleton<DataManager>
    {
        [Tooltip("File format used to save and load data. Read once in Awake; changing it at runtime has no effect.")]
        [SerializeField]
        private FileFormat _saveFileFormat = FileFormat.Binary;

        private IDataService _dataService;

        /// <summary>
        /// Initializes the file data service for the selected save format.
        /// </summary>
        protected override void Awake()
        {
            base.Awake();

            _dataService = CreateDataService(_saveFileFormat);
        }

        /// <summary>
        /// Serializes and saves any arbitrary savable data object to persistent storage.
        /// </summary>
        /// <typeparam name="T">The type of the data object being saved.</typeparam>
        /// <param name="data">The data object instance to serialize and persist.</param>
        /// <param name="fileName">The target file name (without extension) to save under.</param>
        /// <param name="overwrite">Whether to overwrite an existing file if it already exists (defaults to true).</param>
        public void Save<T>(T data, string fileName, bool overwrite = true) where T : class
        {
            if (data == null)
            {
                SDLogger.Warning("Cannot save null data object.");
                return;
            }

            try
            {
                _dataService.Save(data, fileName, overwrite);
            }
            catch (System.Exception ex)
            {
                SDLogger.Exception(ex);
            }
        }

        /// <summary>
        /// Loads and deserializes a savable data object from persistent storage.
        /// </summary>
        /// <typeparam name="T">The type of the savable data object expected to be loaded.</typeparam>
        /// <param name="fileName">The target file name (without extension) to read from.</param>
        /// <returns>The deserialized data object of type T, or null if the file does not exist or cannot be read.</returns>
        public T Load<T>(string fileName) where T : class, new()
        {
            try
            {
                return _dataService.Load<T>(fileName);
            }
            catch (System.Exception ex)
            {
                SDLogger.Exception(ex);
                return null;
            }
        }

        /// <summary>
        /// Deletes a specific save file from persistent storage.
        /// </summary>
        /// <param name="fileName">The name of the file (without extension) to delete.</param>
        public void Delete(string fileName)
        {
            _dataService.Delete(fileName);
        }

        /// <summary>
        /// Binds a single scene component implementing IBind{TData} to the provided data model.
        /// If the data model reference is null, a new instance is created dynamically.
        /// </summary>
        /// <typeparam name="T">The MonoBehaviour component type in the scene that implements IBind{TData}.</typeparam>
        /// <typeparam name="TData">The savable data model type being bound.</typeparam>
        /// <param name="data">A reference to the data model instance to inject and keep synchronized.</param>
        public static void Bind<T, TData>(TData data)
            where T : MonoBehaviour, IBind<TData>
            where TData : ISavable, new()
        {
            var target = FindFirstObjectByType<T>();
            if (target == null)
            {
                SDLogger.Warning($"No component of type {typeof(T).Name} found in active scene for binding.");
                return;
            }

            data ??= new TData { Id = target.Id };
            target.Bind(data);
            SDLogger.Success($"Successfully bound single target of type {typeof(T).Name}.");
        }

        /// <summary>
        /// Binds a collection of data models to corresponding scene components implementing IBind{TData}.
        /// </summary>
        /// <typeparam name="T">The MonoBehaviour component type in the scene that implements IBind{TData}.</typeparam>
        /// <typeparam name="TData">The savable data model type contained within the collection.</typeparam>
        /// <param name="dataList">The collection of data models to bind across matching scene components.</param>
        public static void BindList<T, TData>(IList<TData> dataList)
            where T : MonoBehaviour, IBind<TData>
            where TData : ISavable, new()
        {
            if (dataList == null)
            {
                return;
            }

            var targets = FindObjectsByType<T>(FindObjectsSortMode.None);
            if (targets == null || targets.Length == 0)
            {
                SDLogger.Warning($"No component of type {typeof(T).Name} found in active scene for binding.");
                return;
            }

            foreach (var target in targets)
            {
                var data = dataList.AsValueEnumerable().FirstOrDefault(d => d.Id == target.Id);

                if (data == null)
                {
                    data = new TData { Id = target.Id };
                    dataList.Add(data);
                }

                target.Bind(data);
            }

            SDLogger.Success($"Successfully bound {targets.Length} item(s) for collection type {typeof(TData).Name}.");
        }

        private static IDataService CreateDataService(FileFormat fileFormat)
        {
            switch (fileFormat)
            {
                case FileFormat.Json:
                    return new JsonFileDataService();
                default:
                    return new BinaryFileDataService();
            }
        }
    }

    /// <summary>
    /// File format used by <see cref="DataManager"/>. Keep values stable: they are serialized in scenes and prefabs.
    /// </summary>
    public enum FileFormat
    {
        Binary = 0,
        Json = 1
    }
}
