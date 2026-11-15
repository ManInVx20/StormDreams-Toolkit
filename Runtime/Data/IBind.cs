using StormDreams.Toolkit.Utilities;

namespace StormDreams.Toolkit.Data
{
    public interface IBind<TData> where TData : ISavable
    {
        SerializableGuid Id { get; set; }

        void Bind(TData data);
    }

    public interface ISavable
    {
        SerializableGuid Id { get; set; }
    }
}
