namespace HTDarsi8;

public class Computer
{
    private int Ram;
    private int Storage;
    private string Keyboard=string.Empty;
    public Computer(){}
    public Computer(int ram, int storage, string keyboard)
    {
        Ram=ram;
        Storage=storage;
        Keyboard=keyboard;
    }

    public void AddRam(int ram)
    {
        Ram=ram;
    }

    public void AddStorage(int storage)
    {
        Storage=storage;
    }
}
