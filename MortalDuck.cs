    public class MortalDuck
    {
    private Duck _duck;
    private IDying _dying;

    public MortalDuck(Duck duck, IDying dying)
    {
        this._duck = duck;
        this._dying = dying;
    }

    public void Talk()
    {
        _duck.Talk();
    }

    public void Move()
    {
        _duck.Move();
    }

    public void Die()
    {
        _dying.Die();
    }

    }