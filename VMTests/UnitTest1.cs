using Cross_Lab4;

namespace VMTests;

public class UnitTest1
{
    [Fact]
        public void LOAD_LoadsValueFromMemoryToRegister()
        {
            var vm = new VM();
            vm.SetMemory(100, 42);

            var program = new List<Instruction>
            {
                new Instruction("LOAD", 0, 100),
                new Instruction("HALT")
            };

            vm.Run(program);

            Assert.Equal(42, vm.GetRegister(0));
        }

        [Fact]
        public void ADD_AddsTwoRegistersCorrectly()
        {
            var vm = new VM();
            vm.SetMemory(100, 10);
            vm.SetMemory(101, 20);

            var program = new List<Instruction>
            {
                new Instruction("LOAD", 0, 100),
                new Instruction("LOAD", 1, 101),
                new Instruction("ADD", 0, 1),
                new Instruction("HALT")
            };

            vm.Run(program);

            Assert.Equal(30, vm.GetRegister(0));
        }

        [Fact]
        public void SUB_SubtractsRegistersCorrectly()
        {
            var vm = new VM();
            vm.SetMemory(100, 20);
            vm.SetMemory(101, 5);

            var program = new List<Instruction>
            {
                new Instruction("LOAD", 0, 100),
                new Instruction("LOAD", 1, 101),
                new Instruction("SUB", 0, 1),
                new Instruction("HALT")
            };

            vm.Run(program);

            Assert.Equal(15, vm.GetRegister(0));
        }

        [Fact]
        public void JNZ_PerformsJumpWhenRegisterIsNotZero()
        {
            var vm = new VM();
            vm.SetMemory(100, 2);
            vm.SetMemory(101, 1);
            vm.SetMemory(102, 0);

            var program = new List<Instruction>
            {
                new Instruction("LOAD", 0, 100), // r0 = 2
                new Instruction("LOAD", 1, 101), // r1 = 1
                new Instruction("SUB", 0, 1),    // r0 = 1
                new Instruction("JNZ", 0, 5),    // jump to 5
                new Instruction("LOAD", 2, 102), // should be skipped
                new Instruction("HALT")
            };

            vm.Run(program);

            Assert.Equal(1, vm.GetRegister(0));
            Assert.Equal(0, vm.GetRegister(2));
        }

        [Fact]
        public void JNZ_DoesNotJumpWhenRegisterIsZero()
        {
            var vm = new VM();
            vm.SetMemory(100, 0);
            vm.SetMemory(101, 99);

            var program = new List<Instruction>
            {
                new Instruction("LOAD", 0, 100), // r0 = 0
                new Instruction("JNZ", 0, 4),    // no jump
                new Instruction("LOAD", 1, 101), // must execute
                new Instruction("HALT"),
                new Instruction("LOAD", 2, 101)
            };

            vm.Run(program);

            Assert.Equal(99, vm.GetRegister(1));
            Assert.Equal(0, vm.GetRegister(2));
        }

        [Fact]
        public void UnknownInstruction_ThrowsException()
        {
            var vm = new VM();

            var program = new List<Instruction>
            {
                new Instruction("MUL", 0, 1),
                new Instruction("HALT")
            };

            Assert.Throws<InvalidOperationException>(() => vm.Run(program));
        }
}