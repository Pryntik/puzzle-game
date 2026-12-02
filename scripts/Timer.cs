using Godot;

public partial class Timer: Label
{
    public static double value = 0;
    public static double maxValue = 300;
    public static bool isStop = false;
    public override void _Ready()
    {
        Update();
    }

    public override void _Process(double delta)
    {
        if (!isStop)
        {            
            value += delta;
            if (value >= maxValue) value = maxValue;
            Update();
        }
    }

    public void Update()
    {
        Text = FormatHMS(value);
    }

    public void Change(double newValue)
    {
        value = newValue;
        Text = FormatHMS(value);
    }

    public static bool IsOver()
    {
        return value >= maxValue;
    }

    public string FormatHMS(double time)
    {
        int minutes = (int)(time % 3600 / 60);
        int seconds = (int)(time % 60);
        if (time >= maxValue)
        {
            minutes = (int)(maxValue / 60);
            seconds = 0;
        } 

        return $"{minutes:D2}:{seconds:D2}";
    }
}