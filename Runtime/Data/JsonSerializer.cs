using Newtonsoft.Json;

namespace StormDreams.Toolkit.Data
{
    public class JsonSerializer : ISerializer<string>
    {
        private readonly JsonSerializerSettings _settings;

        public JsonSerializer()
        {
            _settings = new JsonSerializerSettings
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                Formatting = Formatting.None,
                TypeNameHandling = TypeNameHandling.None
            };
        }

        public string Serialize<T>(T obj) => JsonConvert.SerializeObject(obj, _settings);

        public T Deserialize<T>(string json) => JsonConvert.DeserializeObject<T>(json, _settings);
    }
}
