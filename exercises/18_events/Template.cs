using System;

public class TimerEventArgs : EventArgs
{
    public int Ticks { get; }

    // TODO: Set Ticks from the constructor parameter.
    public TimerEventArgs(int ticks)
    {
        throw new NotImplementedException();
    }
}

public class EventTimer
{
    private int _ticks;
    public event EventHandler<TimerEventArgs>? Elapsed;

    // TODO: Increment _ticks and raise Elapsed with the current tick count.
    public void Tick()
    {
        throw new NotImplementedException();
    }
}

public class Thermostat
{
    private double _temperature;
    public event EventHandler<double>? TemperatureChanged;

    // TODO: Get/set temperature. Fire TemperatureChanged on set.
    public double Temperature
    {
        get => throw new NotImplementedException();
        set => throw new NotImplementedException();
    }

    // TODO: Subscribe handler to TemperatureChanged. Return an Action that unsubscribes it.
    public Action Subscribe(Action<double> handler)
    {
        throw new NotImplementedException();
    }
}
