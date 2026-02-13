using System;

class Player
{
    public string Name;
    public int Number;
    public string Position;
    public string Team;

    private string lastAction = "";


    public void ScoreGoal()
    {
        lastAction = $"{Name} scores a goal!";
    }
    public void AssistGoal(string playerName)
    {
        lastAction = $"{Name} assists a goal for {playerName}.";
    }

    public string GetInfo()
    {
        return $"Name: {Name}\nNumber: {Number}\nPosition: {Position}\nTeam: {Team}";
    }
    public string GetLastAction()
    {
        return lastAction;
    }
}