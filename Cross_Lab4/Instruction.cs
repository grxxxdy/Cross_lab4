namespace Cross_Lab4;

public class Instruction
{
    public string Op { get; }
    public int[] Args { get; }

    public Instruction(string op, params int[] args)
    {
        Op = op;
        Args = args;
    }
}