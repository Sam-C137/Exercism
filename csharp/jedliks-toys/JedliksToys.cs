class RemoteControlCar(int battery = 100, int distance = 0)
{
    private int _distance = distance;
    private int _battery = battery;

    public static RemoteControlCar Buy()
    {
        return new RemoteControlCar();
    }

    public string DistanceDisplay()
    {
        return $"Driven {_distance} meters";
    }

    public string BatteryDisplay()
    {
        var msg = _battery <= 0 ? "empty" : $"at {_battery}%";
        return $"Battery {msg}";
    }

    public void Drive()
    {
        if (_battery <= 0) return;
        _distance += 20;
        _battery -= 1;
    }
}
