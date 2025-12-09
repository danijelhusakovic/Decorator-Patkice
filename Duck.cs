public class Duck
{
    private IMovement _movement;
    private ITalking _talking;

    public Duck(IMovement movement, ITalking talking)
    {
        this._movement = movement;
        this._talking = talking;
    }

    public void Move()
    {
        _movement.Move();
    }

    public void Talk()
    {
        _talking.Talk();
    }
}