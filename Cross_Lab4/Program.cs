namespace Cross_Lab4;

class Program
{
    static void Main()
    {
        VM vm = new VM();

        vm.SetMemory(100, 3); // r0 <- 3
        vm.SetMemory(101, 0); // r1 <- 0 (sum)
        vm.SetMemory(102, 1); // r2 <- 1 (sub)
        
        var program = new List<Instruction>
        {
            new Instruction("LOAD", 0, 100),  // r0 = mem[100] = 3
            new Instruction("LOAD", 1, 101),  // r1 = mem[101] = 0
            new Instruction("ADD", 1, 0),     // r1 = r1 + r0
            new Instruction("LOAD", 2, 102),  // r2 = 1
            new Instruction("SUB", 0, 2),     // r0 = r0 - 1
            new Instruction("JNZ", 0, 2),     // if r0 != 0 goto 2
            new Instruction("HALT")
        };

        vm.Run(program);

        Console.WriteLine($"\nResult: {vm.GetRegister(1)}");
    }
}