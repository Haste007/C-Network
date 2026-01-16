namespace TCPTest;

public class GameManager
{
    RPS? P1 = null;
    RPS? P2 = null;
    public GameResult Play(RPS you, RPS them)
    {
        if (you == them) return GameResult.Draw;

        return (you - them + 3) % 3 == 1
            ? GameResult.Win
            : GameResult.Loss;
    }

    public void Throw(RPS Choice, bool p)
    {
        if(p && P1 is null) P1 = Choice;
        if(!p && P2 is null) P2 = Choice;
    }

    public void Reset()
    {
        P1 = null;
        P2 = null;
    }

}

public enum RPS
{
    Rock,
    Paper,
    Scissors
}

public enum GameResult
{
    Win,
    Loss,
    Draw
}