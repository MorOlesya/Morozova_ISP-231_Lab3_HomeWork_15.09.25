namespace Morozova_ISP_231_Lab3_HomeWork_15._09._25
{
    internal class HomeWork
    {
        static void Main(string[] args)
        {
            TrafficLight current_light = TrafficLight.Green;
            switch (current_light)
            {
                case TrafficLight.Green:
                    Console.WriteLine($"Следующий цвет: {TrafficLight.Red}");
                    break;
            }

        }
    }
    enum TrafficLight { Red, Yellow, Green }
}
