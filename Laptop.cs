namespace HTDarsi8;

public class Laptop
{
    private int weight;
    public Laptop() { }

    public void WeightCheck()
    {
        if (weight <= 2)
        {
            Console.WriteLine($"Notbuk xelo sabuk ast.");
        }
        else if(weight>2 && weight < 2)
        {
            Console.WriteLine($"vazni notbuk miyona ast. ");
        }
    }
}
