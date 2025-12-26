using System;
class Motorcycle
{
    private int driverIntensity;
    private string driverName;
    public Motorcycle(int intensity = 0, string name = "")
    {
        if (intensity >10)
        {
            intensity = 10;
        }
        driverIntensity = intensity;
        driverName = name;
    }
} // 0-2 