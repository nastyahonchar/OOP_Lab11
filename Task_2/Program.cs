using System;
using System.Reflection;

namespace P02_BlackBoxInteger
{
    public class BlackBoxInteger
    {
        private static int DefaultValue = 0;

        private int innerValue;

        private BlackBoxInteger(int innerValue)
        {
            this.innerValue = innerValue;
        }

        private BlackBoxInteger()
        {
            this.innerValue = DefaultValue;
        }

        private void Add(int addend)
        {
            this.innerValue += addend;
        }

        private void Subtract(int subtrahend)
        {
            this.innerValue -= subtrahend;
        }

        private void Multiply(int multiplier)
        {
            this.innerValue *= multiplier;
        }

        private void Divide(int divider)
        {
            this.innerValue /= divider;
        }

        private void LeftShift(int shifter)
        {
            this.innerValue <<= shifter;
        }

        private void RightShift(int shifter)
        {
            this.innerValue >>= shifter;
        }
    }

    public class BlackBoxIntegerTests
    {
        public static void Main()
        {
            Type type = typeof(BlackBoxInteger);

            ConstructorInfo constructor = type.GetConstructor(BindingFlags.Instance | BindingFlags.NonPublic, null, Type.EmptyTypes, null);

            object blackBox = constructor.Invoke(null);

            FieldInfo field = type.GetField("innerValue", BindingFlags.Instance | BindingFlags.NonPublic);

            string input;
            while ((input = Console.ReadLine()) != "END")
            {
                string[] info = input.Split('_');
                string methodName = info[0];
                int argument = int.Parse(info[1]);

                MethodInfo method = type.GetMethod(methodName, BindingFlags.Instance | BindingFlags.NonPublic);

                method.Invoke(blackBox, new object[] { argument });

                Console.WriteLine(field.GetValue(blackBox));
            }
        }
    }
}
