using Godot;

public partial class Heart: Label
{
    public static int value = 3;
    public override void _Ready()
    {
        Update();
    }

    public void Update()
    {
        Text = value.ToString();
    }

    public void Change(int newValue)
    {
        value = newValue;
        Text = value.ToString();
    }

    public static bool IsOver()
    {
        return value <= 0;
    }
}