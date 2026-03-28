using Variant1;
class Program
{
    public static void Main()
    {
        FileResource file = new FileResource("report.txt");
        NetworkResource network = new NetworkResource("api.company.local");
        ResourceManager<Resource> manager = new ResourceManager<Resource>();

        manager.Add(file);
        manager.Add(network);
        manager.OpenAll();
        file.Dispose();
        manager.CloseAll();
    }
    
}