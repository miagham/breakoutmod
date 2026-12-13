namespace BreakoutBoring
{
    public enum BlockState { Normal, Hit, Broken }

    public class Block
    {
        public int HitsRemaining { get; private set; }
        public BlockState BlockState { get; private set; }

        public Block(int hitsRequired = 2)
        {
            HitsRemaining = hitsRequired;
            BlockState = BlockState.Normal;
        }
        public virtual void Hit()
        {
            if (HitsRemaining > 0)
                HitsRemaining--;

            BlockState = HitsRemaining == 0 ? BlockState.Broken : BlockState.Hit;
        }
    }
}
