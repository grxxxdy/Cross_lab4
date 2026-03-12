namespace Cross_Lab4;

public class VM
{
    private readonly int[] mem;
    private readonly int[] regs;
    private int pc;

    public VM(int memSize = 256)
    {
        mem = new int[memSize];
        regs = new int[4];
        pc = 0;
    }

    public void SetMemory(int address, int value)
    {
        mem[address] = value;
    }

    public int GetRegister(int index)
    {
        return regs[index];
    }

    public void Run(List<Instruction> program)
    {
        pc = 0;

        while (true)
        {
            Instruction instr = program[pc];
            string op = instr.Op;
            int[] args = instr.Args;

            Console.WriteLine($"\nPC = {pc} | Executing: {op} {string.Join(", ", args)}");

            pc++;

            if (op == "LOAD")
            {
                int r = args[0];
                int addr = args[1];
                regs[r] = mem[addr];
            }
            else if (op == "STORE")
            {
                int r = args[0];
                int addr = args[1];
                mem[addr] = regs[r];
            }
            else if (op == "ADD")
            {
                int r1 = args[0];
                int r2 = args[1];
                regs[r1] += regs[r2];
            }
            else if (op == "SUB")
            {
                int r1 = args[0];
                int r2 = args[1];
                regs[r1] -= regs[r2];
            }
            else if (op == "JNZ")
            {
                int r = args[0];
                int label = args[1];
                if (regs[r] != 0)
                    pc = label;
            }
            else if (op == "HALT")
            {
                PrintState();
                Console.WriteLine("\nHALT");
                break;
            }
            else
            {
                throw new InvalidOperationException($"Unknown operation: {op}");
            }

            PrintState();
        }
    }

    private void PrintState()
    {
        Console.Write("Registers: ");
        for (int i = 0; i < regs.Length; i++)
            Console.Write($"r{i}={regs[i]} ");
        Console.WriteLine();
    }
}