class RemoteControlCar(int speed = 0, int batteryDrain = 0)
{
    private int _speed = speed;
    private int _batteryDrain = batteryDrain;
    private int _battery = 100;
    private int _distance;
    // TODO: define the constructor for the 'RemoteControlCar' class

    public bool BatteryDrained()
    {
        return _battery < _batteryDrain;
    }

    public int DistanceDriven()
    {
        return _distance;
    }

    public void Drive()
    {
        if(BatteryDrained()) return;
       _distance += _speed;
       _battery -= _batteryDrain;
    }

    public static RemoteControlCar Nitro()
    {
        return new RemoteControlCar(50, 4);
    }
}

class RaceTrack(int distance = 0)
{
    private int _distance = distance;
    // TODO: define the constructor for the 'RaceTrack' class

    public bool TryFinishTrack(RemoteControlCar car)
    {
        while(!car.BatteryDrained())
        {
            car.Drive();
        }
        return car.DistanceDriven() >= _distance;
    }
}
