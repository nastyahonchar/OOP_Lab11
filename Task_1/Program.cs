using System;
using System.Globalization;
using System.IO;
using System.Numerics;
using System.Text;
using System.Threading;
using System.Reflection;

namespace P01_HarvestingFields
{
    class HarvestingFields
    {
        private int testInt;
        public double testDouble;
        protected string testString;
        private long testLong;
        protected double aDouble;
        public string aString;
        private Calendar aCalendar;
        public StringBuilder aBuilder;
        private char testChar;
        public short testShort;
        protected byte testByte;
        public byte aByte;
        protected StringBuilder aBuffer;
        private BigInteger testBigInt;
        protected BigInteger testBigNumber;
        protected float testFloat;
        public float aFloat;
        private Thread aThread;
        public Thread testThread;
        private object aPredicate;
        protected object testPredicate;
        public object anObject;
        private object hiddenObject;
        protected object fatherMotherObject;
        private string anotherString;
        protected string moarString;
        public int anotherIntBitesTheDust;
        private Exception internalException;
        protected Exception inheritableException;
        public Exception justException;
        public Stream aStream;
        protected Stream moarStreamz;
        private Stream secretStream;
    }

    public class HarvestingFieldsTest
    {
        public static void Main()
        {
            Type type = typeof(HarvestingFields);

            string input;
            while ((input = Console.ReadLine()!) != "HARVEST")
            {
                PrintFields(type, input);
            }
        }

        private static void PrintFields(Type type, string accessModifier)
        {
            FieldInfo[] fields;

            switch (accessModifier)
            {
                case "private":
                    fields = type.GetFields(BindingFlags.NonPublic | BindingFlags.Instance);
                    break;
                case "protected":
                    fields = type.GetFields(BindingFlags.NonPublic | BindingFlags.Instance);
                    break;
                case "public":
                    fields = type.GetFields(BindingFlags.Public | BindingFlags.Instance);
                    break;
                case "all":
                    fields = type.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                    break;
                default:
                    fields = Array.Empty<FieldInfo>();
                    break;
            }

            foreach (var field in fields)
            {
                if (accessModifier == "private" && !field.IsPrivate) 
                    continue;
                if (accessModifier == "protected" && !field.IsFamily) 
                    continue;

                string access = field.IsPublic ? "public" : field.IsPrivate ? "private" : field.IsFamily ? "protected" : "";

                Console.WriteLine($"{access} {field.FieldType.Name} {field.Name}");
            }
        }
    }
}