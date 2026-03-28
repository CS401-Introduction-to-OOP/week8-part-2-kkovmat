namespace Variant1;
abstract class Resource
{
    private string name;
    public string Name
    {
        get => name;
        private set
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new Exception("Name cannot be empty.");
            }
            name = value;
        }
    }
    public bool IsOpen
    {
        get;
        protected set;
    }

    protected Resource(string name)
    {
        Name = name;
        IsOpen = false;
    }


    abstract public void Open();
    abstract public void Close();
}