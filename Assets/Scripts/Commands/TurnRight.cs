
public class TurnRight: Command  
{
    private BikeController _bikeController;
    public TurnRight(BikeController bikeController)
    {
        _bikeController = bikeController;
    }

    public void execute()
    {
        _bikeController.Turn(BikeController.Direction.Right);
    }
}
 
