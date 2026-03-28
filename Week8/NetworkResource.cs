namespace Variant1;
class NetworkResource : Resource, IDisposable
{
    public NetworkResource(string name) : base(name)
    {
        
    }

    public override void Open()
    {
        if (!IsOpen)
        {
            IsOpen = true;    
        }
        

    }

    public override void Close()
    {
        if (IsOpen)
        {
            IsOpen = false;
        }
    }

    public void Dispose()
    {
        Close();
        Console.WriteLine("Network resource was closed.");
    }
}