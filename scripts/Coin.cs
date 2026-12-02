using Godot;

public partial class Coin: Label
{
    public static int value = 0;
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
}