class Lasagna
{
    private const int ExpectedTimeMinutes = 40;
    private const int LayerTimeMinutes = 2;
    // TODO: define the 'ExpectedMinutesInOven()' method
    public int ExpectedMinutesInOven() => ExpectedTimeMinutes;

    // TODO: define the 'RemainingMinutesInOven()' method
    public int RemainingMinutesInOven(int mins) => ExpectedTimeMinutes - mins;

    // TODO: define the 'PreparationTimeInMinutes()' method
    public int PreparationTimeInMinutes(int layers) => layers * LayerTimeMinutes;

    // TODO: define the 'ElapsedTimeInMinutes()' method
    public int ElapsedTimeInMinutes(int layers, int minutes) => layers * LayerTimeMinutes + minutes;
}
