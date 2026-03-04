using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Sharpfy.Run("timer_event_args", () =>
        {
            var args = new TimerEventArgs(5);

            Sharpfy.AssertEq(args.Ticks, 5, "Ticks is 5");
        });

        Sharpfy.Run("event_timer_tick", () =>
        {
            var timer = new EventTimer();
            var recorded = new List<int>();
            timer.Elapsed += (sender, e) => recorded.Add(e.Ticks);

            timer.Tick();
            timer.Tick();
            timer.Tick();

            Sharpfy.AssertEq(recorded.Count, 3, "three ticks recorded");
            Sharpfy.AssertEq(recorded[0], 1, "first tick is 1");
            Sharpfy.AssertEq(recorded[1], 2, "second tick is 2");
            Sharpfy.AssertEq(recorded[2], 3, "third tick is 3");
        });

        Sharpfy.Run("event_timer_no_subscribers", () =>
        {
            var timer = new EventTimer();

            timer.Tick();
            Sharpfy.AssertTrue(true, "tick with no subscribers does not throw");
        });

        Sharpfy.Run("thermostat_temperature_changed", () =>
        {
            var thermostat = new Thermostat();
            var readings = new List<double>();
            thermostat.TemperatureChanged += (sender, temp) => readings.Add(temp);

            thermostat.Temperature = 72.5;
            thermostat.Temperature = 68.0;

            Sharpfy.AssertEq(readings.Count, 2, "two changes recorded");
            Sharpfy.AssertEq(readings[0], 72.5, "first reading is 72.5");
            Sharpfy.AssertEq(readings[1], 68.0, "second reading is 68.0");
            Sharpfy.AssertEq(thermostat.Temperature, 68.0, "property returns current temperature");
        });

        Sharpfy.Run("thermostat_subscribe_returns_unsubscribe", () =>
        {
            var thermostat = new Thermostat();
            var readings = new List<double>();
            var unsubscribe = thermostat.Subscribe(temp => readings.Add(temp));

            thermostat.Temperature = 70.0;
            Sharpfy.AssertEq(readings.Count, 1, "one reading before unsubscribe");

            unsubscribe();
            thermostat.Temperature = 80.0;
            Sharpfy.AssertEq(readings.Count, 1, "still one reading after unsubscribe");
        });

        Sharpfy.Run("thermostat_multiple_subscribers", () =>
        {
            var thermostat = new Thermostat();
            var log1 = new List<double>();
            var log2 = new List<double>();
            thermostat.Subscribe(temp => log1.Add(temp));
            thermostat.Subscribe(temp => log2.Add(temp));

            thermostat.Temperature = 55.0;

            Sharpfy.AssertEq(log1.Count, 1, "first subscriber got the event");
            Sharpfy.AssertEq(log2.Count, 1, "second subscriber got the event");
            Sharpfy.AssertEq(log1[0], 55.0, "first subscriber got 55.0");
            Sharpfy.AssertEq(log2[0], 55.0, "second subscriber got 55.0");
        });

        Sharpfy.Report();
    }
}
