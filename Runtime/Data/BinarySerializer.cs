using MemoryPack;

namespace StormDreams.Toolkit.Data
{
    public class BinarySerializer : ISerializer<byte[]>
    {
        public byte[] Serialize<T>(T obj) => MemoryPackSerializer.Serialize(obj);

        public T Deserialize<T>(byte[] data) => MemoryPackSerializer.Deserialize<T>(data);
    }
}
