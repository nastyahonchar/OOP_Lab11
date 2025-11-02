using System;
using System.Collections.Generic;
using System.Reflection;

class TrafficLight
{
    private static string[] Order = { "Red", "Green", "Yellow" };
    private int currentIndex;

    public TrafficLight(string initialColor)
    {
        currentIndex = Array.IndexOf(Order, initialColor);
        if (currentIndex == -1)
            throw new ArgumentException("Invalid initial color");
    }

    private void Update()
    {
        currentIndex = (currentIndex + 1) % Order.Length;
    }
}

class Program
{
    static void Main()
    {
        string[] colors = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        int n = int.Parse(Console.ReadLine());

        Type type = typeof(TrafficLight);
        MethodInfo updateMethod = type.GetMethod("Update", BindingFlags.Instance | BindingFlags.NonPublic);
        FieldInfo currentIndexField = type.GetField("currentIndex", BindingFlags.Instance | BindingFlags.NonPublic);
        FieldInfo orderField = type.GetField("Order", BindingFlags.Static | BindingFlags.NonPublic);

        object[] orderArray = (object[])orderField.GetValue(null);

        List<object> lights = new List<object>();
        foreach (string color in colors)
        {
            object light = Activator.CreateInstance(type, color);
            lights.Add(light);
        }

        for (int i = 0; i < n; i++)
        {
            foreach (var light in lights)
            {
                updateMethod.Invoke(light, null);
            }

            string[] states = new string[lights.Count];
            for (int j = 0; j < lights.Count; j++)
            {
                int index = (int)currentIndexField.GetValue(lights[j]);
                states[j] = (string)orderArray[index];
            }

            Console.WriteLine(string.Join(" ", states));
        }
    }
}

