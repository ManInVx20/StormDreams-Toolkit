namespace StormDreams.Toolkit.Data
{
    public interface ISerializer<TFormat>
    {
        TFormat Serialize<T>(T obj);
        T Deserialize<T>(TFormat data);
    }
}
