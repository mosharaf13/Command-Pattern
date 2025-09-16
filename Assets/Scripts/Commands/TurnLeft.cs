
public class TurnLeft: Command   
{
    private BikeController _bikeController;
    public TurnLeft(BikeController bikeController)
    {
        _bikeController = bikeController;
    }

    public void execute()
    {
        _bikeController.Turn(BikeController.Direction.Left);
    }
}
 
