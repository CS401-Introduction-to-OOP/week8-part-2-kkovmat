namespace Variant1;
class FileResource : Resource, IDisposable
{
    FileStream fs;
    public FileResource(string name) : base(name)
    {
        
    } 

    public override void Open()
    {
        if (!IsOpen)
        {
            fs = new FileStream(Name, FileMode.Open); 
            IsOpen = true;   
        }
        
    }
    public override void Close()
    {
        if (IsOpen)
        {
            fs.Dispose();
            IsOpen = false;
        }
    }

    public void Dispose()
    {
        Close();
        Console.WriteLine("File resource was closed.");
    }
}