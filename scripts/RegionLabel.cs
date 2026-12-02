using Godot;
using Godot.Collections;
using System;
using System.Linq;

public partial class RegionLabel: Label
{
    public Sprite2D randomSprite = null;
    public string randomName = null;
    public override void _Ready()
    {
        Change();
    }

    public override void _Process(double delta)
    {
        if (ScoreBar.isGameOver) EndText();
    }

    public void EndText()
    {
        if (ScoreBar.isGameOver)
        {
            Regions regions = GetNode<Regions>("../regions");
            if (Timer.IsOver()) Text = "Temps écoulé !";
            else if (Heart.IsOver()) Text = "Nombre de vies épuisé !";
            else if (regions.IsOver()) Text = "Toutes les régions ont été trouvées !";
        }
    }

    public void Change()
    {
        Regions regions = GetNode<Regions>("../regions");
        Dictionary<Sprite2D, string> notFoundNames = regions.notFoundNames;

        if (notFoundNames.Count >= 1)
        {
            Random random = new();
            var selected = notFoundNames.ElementAt(random.Next(notFoundNames.Count));
            randomSprite = selected.Key;
            randomName = selected.Value;
            Text = randomName;
        }
    }
}