namespace HTDarsi8;

public class Smartphone:Computer
{
    private int Number;
    public Smartphone(string number):base(ram, storage, keyboard){}
    public int TakeSelfies()
    {
        return Number++;
    }
}
