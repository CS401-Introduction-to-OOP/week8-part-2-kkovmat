namespace Variant1;
class ResourceManager<T> where T : Resource
{
    private readonly List<T> resources = new List<T>();

    public void Add(T resource)
    {
        resources.Add(resource);
    }

    public void OpenAll()
    {
        foreach(T resource in resources)
        {
            resource.Open();
        }
    }

    public void CloseAll()
    {
        foreach(T resource in resources)
        {
            resource.Close();
        }
    }
}