using Godot;
using Godot.Collections;

public partial class ScoreBar: Panel
{
    public static bool isGameOver = false;
    public override void _Process(double delta)
    {
        if (!isGameOver) IsGameOver();
    }

    public void IsGameOver()
    {
        Regions regions = GetNode<Regions>("../france/regions");
        Dictionary<Sprite2D, string> notFoundNames = regions.notFoundNames;

        if (Timer.IsOver() || Heart.IsOver() || regions.IsOver())
        {
            isGameOver = true;
            Timer.isStop = true;
        }
        else
        {
            isGameOver = false;
        }
    }
}